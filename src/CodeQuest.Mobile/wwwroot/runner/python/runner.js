// Runs learner Python with Pyodide in a web worker that is terminated on timeout. Offline.
// window.codeQuestRunners.python.run(files, inputs, { timeoutMs, maxOutputChars, assetBase }) -> RunOutcome
// window.codeQuestRunners.python.status({ assetBase }) -> { available, description }
// Status strings are the names of CodeQuest.Core.Coding.RunStatus.
(() => {
    'use strict';

    const scriptBase = new URL('./', document.currentScript ? document.currentScript.src : document.baseURI).href;
    const DEFAULTS = { timeoutMs: 5000, maxOutputChars: 20000, memoryLimitMb: 256, loadTimeoutMs: 60000 };
    const FILES = {
        'worker.js': 'worker.js',
        'harness.py': 'harness.py',
        'pyodide.mjs': 'pyodide/pyodide.mjs',
        'pyodide.asm.mjs': 'pyodide/pyodide.asm.mjs',
        'pyodide.asm.wasm': 'pyodide/pyodide.asm.wasm',
        'python_stdlib.zip': 'pyodide/python_stdlib.zip',
        'pyodide-lock.json': 'pyodide/pyodide-lock.json',
    };

    const cache = new Map(); // assetBase -> Promise of the files
    let host = null; // the live worker
    let queue = Promise.resolve();
    let nextId = 1;
    let stops = 0; // how often the learner has pressed Stop
    let abort = null; // ends the program that is running now

    // fetch() first; XMLHttpRequest for web views whose custom scheme fetch() rejects (status 0 is normal there).
    async function load(url) {
        try {
            const response = await fetch(url);
            if (response.ok) return await response.arrayBuffer();
        } catch { /* try XHR */ }
        return new Promise((resolve, reject) => {
            const xhr = new XMLHttpRequest();
            xhr.open('GET', url);
            xhr.responseType = 'arraybuffer';
            xhr.onload = () => ((xhr.status === 200 || xhr.status === 0) && xhr.response && xhr.response.byteLength
                ? resolve(xhr.response) : reject(new Error(`Couldn't load ${url} (${xhr.status})`)));
            xhr.onerror = () => reject(new Error(`Couldn't load ${url}`));
            xhr.send();
        });
    }

    function assets(base) {
        if (!cache.has(base)) {
            const names = Object.keys(FILES);
            const promise = Promise.all(names.map((name) => load(new URL(FILES[name], base).href)))
                .then((buffers) => Object.fromEntries(names.map((name, i) => [name, buffers[i]])));
            promise.catch(() => cache.delete(base));
            cache.set(base, promise);
        }
        return cache.get(base);
    }

    // Starts one worker and waits until Python is ready in it.
    function boot(files, urls, workerUrl, options) {
        return new Promise((resolve, reject) => {
            const worker = new Worker(workerUrl, { type: 'module' });
            const fail = (message) => {
                clearTimeout(timer);
                worker.terminate();
                reject(new Error(message));
            };
            const timer = setTimeout(() => fail('Python took too long to start.'), options.loadTimeoutMs);
            worker.onerror = (event) => { event.preventDefault(); fail(event.message || 'The Python worker failed to start.'); };
            worker.onmessage = (event) => {
                if (event.data.type === 'ready') {
                    clearTimeout(timer);
                    resolve({ worker, description: event.data.description });
                } else if (event.data.type === 'failed') {
                    fail(event.data.message);
                }
            };
            const { 'worker.js': _, ...rest } = files;
            worker.postMessage({ type: 'init', files: rest, urls, memoryLimitMb: options.memoryLimitMb });
        });
    }

    async function start(options) {
        const base = options.assetBase;
        if (host && host.base === base && host.memoryLimitMb === options.memoryLimitMb) return host;
        stop();
        const files = await assets(base);
        const urls = { 'pyodide.mjs': new URL(FILES['pyodide.mjs'], base).href, 'pyodide.asm.mjs': new URL(FILES['pyodide.asm.mjs'], base).href };
        const blob = URL.createObjectURL(new Blob([files['worker.js']], { type: 'text/javascript' }));
        let booted;
        try {
            // A blob worker doesn't depend on the web view being able to start workers from its custom scheme.
            booted = await boot(files, urls, blob, options);
        } catch (first) {
            try {
                booted = await boot(files, urls, new URL(FILES['worker.js'], base).href, options);
            } catch {
                throw first;
            }
        } finally {
            URL.revokeObjectURL(blob);
        }
        host = { ...booted, base, memoryLimitMb: options.memoryLimitMb };
        return host;
    }

    function stop() {
        if (host) host.worker.terminate();
        host = null;
    }

    const outcome = (status, runs, message) => ({ status, compilation: [], runs, message });

    // Same rule as PythonRunner.ParseTraceback: the last frame in one of the program's files, and the last line of stderr.
    function diagnostics(stderr, names) {
        const frames = [...stderr.matchAll(/File "(?:[^"\n]*[\\/])?([^"\\/\n]+)", line (\d+)/g)].filter((f) => names.includes(f[1]));
        if (!stderr.trim() || frames.length === 0) return [];
        const message = stderr.trimEnd().split('\n').pop().trim();
        const [, file, line] = frames[frames.length - 1];
        return [{ severity: 'Error', message, line: Number(line), column: 1, code: null, ...(file === 'main.py' ? {} : { file }) }];
    }

    function runOne(live, files, input, fresh, options) {
        return new Promise((resolve) => {
            const id = nextId++;
            const { worker } = live;
            const out = { stdout: '', stderr: '' };
            let timer = null;
            let started = 0;
            const finish = (status, exitCode, durationMs, kill) => {
                clearTimeout(timer);
                abort = null;
                worker.onmessage = worker.onerror = null;
                if (kill) stop();
                // Cutting at the limit can split a surrogate pair, which .NET refuses to read as JSON.
                const stdout = out.stdout.toWellFormed();
                const stderr = out.stderr.toWellFormed().replaceAll('/tmp/codequest-run/', '');
                resolve({
                    status, stdout, stderr, exitCode,
                    durationMs: Math.round(durationMs), diagnostics: diagnostics(stderr, files.map((f) => f.name)),
                });
            };
            const elapsed = () => performance.now() - started;
            abort = () => finish('RuntimeError', null, started ? elapsed() : 0, true);
            worker.onerror = (event) => {
                event.preventDefault();
                out.stderr += 'Fatal Python error: the interpreter stopped unexpectedly\n';
                finish('RuntimeError', 1, elapsed(), true);
            };
            worker.onmessage = (event) => {
                const message = event.data;
                if (!message || message.id !== id) return;
                if (message.type === 'started') {
                    started = performance.now();
                    clearTimeout(timer);
                    timer = setTimeout(() => finish('TimedOut', null, elapsed(), true), options.timeoutMs);
                } else if (message.type === 'output') {
                    const stream = message.stream === 'stderr' ? 'stderr' : 'stdout';
                    const room = options.maxOutputChars - out.stdout.length - out.stderr.length;
                    if (room > 0) out[stream] += String(message.text).slice(0, room);
                } else if (message.type === 'overflow') {
                    finish('OutputLimit', null, elapsed(), true);
                } else if (message.type === 'done') {
                    if (message.fatal) out.stderr += message.fatal;
                    const exitCode = Number(message.exitCode);
                    // As on the server: a crash that mentions MemoryError counts as running out of memory.
                    const memory = exitCode !== 0 && out.stderr.includes('MemoryError');
                    const status = memory ? 'MemoryLimit' : exitCode === 0 ? 'Success' : 'RuntimeError';
                    finish(status, memory ? null : exitCode, Number(message.durationMs), Boolean(message.recycle));
                }
            };
            // In case the worker is wedged and never says it started.
            timer = setTimeout(() => { started = performance.now(); finish('TimedOut', null, options.timeoutMs, true); }, options.timeoutMs + 5000);
            worker.postMessage({ type: 'run', id, files, input, fresh, maxOutputChars: options.maxOutputChars });
        });
    }

    function settings(given) {
        const options = { ...DEFAULTS };
        for (const [key, value] of Object.entries(given || {})) {
            if (value !== undefined && value !== null) options[key] = value;
        }
        options.assetBase = new URL(String(options.assetBase || scriptBase).replace(/\/?$/, '/'), document.baseURI).href;
        return options;
    }

    // One program at a time.
    function enqueue(work) {
        const result = queue.then(work);
        queue = result.catch(() => {});
        return result;
    }

    const unavailable = (error) => `Python couldn't be started: ${error && error.message || error}`;

    // Stop: ends the running program, and everything still waiting its turn. .NET throws the result away.
    function cancel() {
        stops++;
        abort?.();
    }

    async function run(program, inputs, given, since) {
        // A string is a program of one file.
        const files = typeof program === 'string' ? [{ name: 'main.py', content: program }]
            : program.map((f) => ({ name: String(f.name), content: String(f.content) }));
        const options = settings(given);
        const list = inputs && inputs.length ? inputs : [''];
        const runs = [];
        for (let i = 0; i < list.length; i++) {
            let live;
            try {
                live = await start(options);
            } catch (error) {
                return outcome('Unavailable', runs, unavailable(error));
            }
            if (since !== stops) break; // stopped while Python was starting, or between two inputs
            // A new worker has an empty folder anyway; otherwise the folder is emptied once per call, as on the server.
            const result = await runOne(live, files, String(list[i] ?? ''), i === 0, options);
            runs.push(result);
            // A program stuck in a loop would use up the whole time limit again on every input.
            if (result.status === 'TimedOut' || since !== stops) break;
        }
        const failed = runs.find((r) => r.status !== 'Success');
        return outcome(failed ? failed.status : 'Success', runs, null);
    }

    async function status(given) {
        try {
            const live = await start(settings(given));
            return { available: true, description: live.description };
        } catch (error) {
            return { available: false, description: unavailable(error) };
        }
    }

    window.codeQuestRunners = window.codeQuestRunners || {};
    window.codeQuestRunners.python = {
        run: (files, inputs, options) => {
            const since = stops;
            return enqueue(() => run(files, inputs, options, since));
        },
        stop: cancel,
        status: (options) => enqueue(() => status(options)),
    };
})();
