// Main-thread wrapper: codeQuestRunners.csharp.run(files, inputs, options) and .status().
// The worker can't be interrupted while learner code runs, so limits are enforced by terminating it here.
// Loaded assemblies, static fields and files stay with a runtime, so each job that ran code ends with a new
// worker, started in the background for the next one.
(() => {
    const scriptBase = document.currentScript?.src
        ? new URL('.', document.currentScript.src).href
        : new URL('.', document.baseURI).href;
    const BOOT_TIMEOUT_MS = 90_000;
    const COMPILE_TIMEOUT_MS = 60_000;

    let host = null; // { worker, ready: Promise<description>, listener }
    let assetBase = scriptBase;
    let queue = Promise.resolve();
    let stops = 0; // how often the learner has pressed Stop
    let abort = null; // ends the job that is running now

    function start(maxMemoryMb) {
        const worker = new Worker(new URL('codequest-csharp-worker.js', assetBase), { type: 'module' });
        const current = { worker, listener: null };
        current.ready = new Promise((resolve, reject) => {
            const timer = setTimeout(() => fail('The C# runtime took too long to start.'), BOOT_TIMEOUT_MS);
            const fail = (message) => { clearTimeout(timer); stop(current); reject(new Error(message)); };
            worker.onmessage = ({ data }) => {
                if (data.type === 'ready') { clearTimeout(timer); resolve(data.description); }
                else if (current.listener) current.listener(data);
                else if (data.type === 'failed') fail(data.message);
            };
            worker.onerror = (event) => {
                event.preventDefault();
                const message = event.message || 'The C# worker could not be loaded.';
                current.listener?.({ type: 'failed', message });
                fail(message);
            };
        });
        current.ready.catch(() => { });
        worker.postMessage({ type: 'boot', maxMemoryMb });
        return current;
    }

    function stop(current) {
        current.worker.terminate();
        if (host === current) host = null;
    }

    function setBase(value) {
        if (!value) return;
        const url = new URL(value.endsWith('/') ? value : value + '/', document.baseURI).href;
        if (url !== assetBase) {
            assetBase = url;
            if (host) stop(host);
        }
    }

    // One worker's share of a job. Resolves when it finishes or has to be replaced.
    function attempt(current, job, outcome) {
        return new Promise((resolve) => {
            let timer;
            let run = null;
            const arm = (ms, onExpire) => { clearTimeout(timer); timer = setTimeout(onExpire, ms); };
            const finish = (kill, more) => {
                clearTimeout(timer);
                current.listener = null;
                abort = null;
                if (kill) stop(current);
                resolve(more);
            };
            const endRun = (status, exitCode, diagnostics) => {
                outcome.runs.push({
                    status,
                    // Cutting at the limit can split a surrogate pair, which .NET refuses to read as JSON.
                    stdout: run.stdout.join('').toWellFormed(),
                    stderr: run.stderr.join('').toWellFormed(),
                    exitCode,
                    durationMs: Math.round(performance.now() - run.startedAt),
                    diagnostics,
                });
                run = null;
            };
            const failed = (message) => {
                if (run) {
                    run.stderr.push(message);
                    endRun('RuntimeError', null, []);
                    finish(true, true);
                } else if (!job.retried && /out ?of ?memory/i.test(message)) {
                    job.retried = true; // the compiler may only have run short in a used runtime
                    finish(true, true);
                } else {
                    outcome.status = 'Unavailable';
                    outcome.message = message;
                    finish(true, false);
                }
            };

            abort = () => finish(true, false);

            current.listener = (data) => {
                switch (data.type) {
                    case 'compiled':
                        clearTimeout(timer);
                        outcome.compilation = data.diagnostics;
                        if (!data.success) {
                            outcome.status = 'CompileError';
                            finish(false, false);
                        }
                        break;
                    case 'run-start':
                        run = { stdout: [], stderr: [], startedAt: performance.now() };
                        arm(job.timeoutMs, () => {
                            endRun('TimedOut', null, []);
                            job.stopped = true; // the rest would only hit the time limit again
                            finish(true, false);
                        });
                        break;
                    case 'output':
                        run?.[data.isError ? 'stderr' : 'stdout'].push(data.text);
                        break;
                    case 'abort':
                        endRun(data.status, null, []);
                        finish(true, true);
                        break;
                    case 'run-end':
                        clearTimeout(timer);
                        endRun(data.reply.status, data.reply.status === 'MemoryLimit' ? null : data.reply.exitCode, data.reply.diagnostics);
                        if (data.reply.dirty) finish(true, true);
                        break;
                    case 'done':
                        finish(false, false);
                        break;
                    case 'failed':
                        failed(data.message);
                        break;
                }
            };

            arm(COMPILE_TIMEOUT_MS, () => failed('Compiling took too long.'));
            current.worker.postMessage({
                type: 'job',
                files: job.files,
                inputs: job.inputs,
                start: outcome.runs.length,
                maxOutputChars: job.maxOutputChars,
            });
        });
    }

    async function execute(job) {
        const outcome = { status: 'Success', compilation: [], runs: [], message: null };
        let more = true;
        while (more) {
            const current = host ??= start(job.maxMemoryMb);
            try {
                await current.ready;
            } catch (error) {
                outcome.status = 'Unavailable';
                outcome.message = error.message;
                return outcome;
            }
            if (job.since !== stops) break; // stopped while the runtime was starting, or between two workers
            more = await attempt(current, job, outcome) && outcome.runs.length < job.inputs.length;
        }

        // Have a fresh runtime warming up for the next call. A compile error ran nothing, so keeps this one.
        if (host && outcome.runs.length) stop(host);
        host ??= start(job.maxMemoryMb);
        if (outcome.status === 'Success') {
            outcome.status = outcome.runs.find((r) => r.status !== 'Success')?.status ?? 'Success';
        }
        return outcome;
    }

    // Stop: ends the running program or compile, and everything still waiting its turn. .NET throws the result away.
    function cancel() {
        stops++;
        abort?.();
    }

    function run(files, inputs, options = {}) {
        setBase(options.assetBase);
        const job = {
            since: stops,
            // A string is a program of one file.
            files: typeof files === 'string' ? [{ name: 'Program.cs', content: files }]
                : files.map((f) => ({ name: String(f.name), content: String(f.content) })),
            inputs: inputs?.length ? inputs.map(String) : [''],
            timeoutMs: options.timeoutMs ?? 5000,
            maxOutputChars: options.maxOutputChars ?? 20_000,
            maxMemoryMb: options.maxMemoryMb ?? 256,
        };
        const result = queue.then(() => execute(job));
        queue = result.catch(() => { });
        return result;
    }

    // Also a way to warm the runtime up before the first run.
    async function status(options = {}) {
        setBase(options.assetBase);
        try {
            const current = host ??= start(options.maxMemoryMb ?? 256);
            return { available: true, description: await current.ready };
        } catch (error) {
            return { available: false, description: error.message };
        }
    }

    globalThis.codeQuestRunners ??= {};
    globalThis.codeQuestRunners.csharp = { run, status, stop: cancel };
})();
