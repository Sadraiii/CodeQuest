// Runs the web languages on this device: JavaScript, TypeScript and React in workers, HTML and CSS in a page
// of their own. Learner code only ever runs inside a sandboxed frame without same-origin rights and with a
// policy that forbids all network access, so it can't reach the app's page, its storage or the internet.
// window.codeQuestRunners.web.run(language, files, inputs, { timeoutMs, maxOutputChars, assetBase }) -> RunOutcome
// window.codeQuestRunners.web.preview(host, language, files, html)
(() => {
    'use strict';

    const scriptBase = new URL('./', document.currentScript ? document.currentScript.src : document.baseURI).href;
    const DEFAULTS = { timeoutMs: 5000, maxOutputChars: 20000, loadTimeoutMs: 60000 };

    // The frame's own script: it owns the workers and passes messages on.
    // A worker that runs learner code can send anything it likes, as often as it likes, so the frame passes on
    // only the messages the runner knows, cut to size, and ends a worker that floods.
    const HOST = `
        const workers = new Map();
        const text = (value, max) => typeof value === 'string' ? value.slice(0, max) : '';
        const known = (m) => {
            switch (m && m.type) {
                case 'ready': case 'started': case 'overflow': return { type: m.type };
                case 'output': return { type: 'output', stream: m.stream === 'stderr' ? 'stderr' : 'stdout', text: text(m.text, 20000) };
                case 'page': return { type: 'page', html: text(m.html, 100000) };
                case 'failed': return { type: 'failed', message: text(m.message, 2000) };
                case 'done': return { type: 'done', failure: m.failure ? { message: text(m.failure.message, 2000), file: text(m.failure.file, 60), line: Number(m.failure.line) || 0 } : null };
                default: return null;
            }
        };
        onmessage = ({ data, source }) => {
            if (source !== parent) return;
            if (data.type === 'start') {
                const url = URL.createObjectURL(new Blob(data.sources, { type: 'text/javascript' }));
                const worker = new Worker(url);
                workers.set(data.worker, worker);
                let messages = 0, chars = 0;
                const pass = (message) => parent.postMessage({ worker: data.worker, message }, '*');
                worker.onmessage = (e) => {
                    if (!data.untrusted) return pass(e.data);
                    const message = known(e.data);
                    messages++;
                    chars += message ? JSON.stringify(message).length : 0;
                    if (messages > 30000 || chars > 500000) {
                        worker.terminate();
                        workers.delete(data.worker);
                        pass({ type: 'overflow' });
                    } else if (message) {
                        pass(message);
                    }
                };
                worker.onerror = (e) => { e.preventDefault(); parent.postMessage({ worker: data.worker, message: { type: 'failed', message: e.message } }, '*'); };
            } else if (data.type === 'post') {
                workers.get(data.worker)?.postMessage(data.message);
            } else if (data.type === 'kill') {
                workers.get(data.worker)?.terminate();
                workers.delete(data.worker);
            }
        };
        parent.postMessage({ hello: true }, '*');
    `;
    const HOST_POLICY = "default-src 'none'; script-src 'unsafe-inline' 'unsafe-eval' blob:; worker-src blob:";

    const frames = new Map(); // 'compile' or 'run' -> Promise of the sandboxed frame that holds the workers
    const homes = new Map(); // worker name -> which of the two
    const listeners = new Map(); // worker name -> function(message)
    let compiler = null; // Promise of the compiler worker's name
    let nextId = 1;
    let queue = Promise.resolve();
    let stops = 0;
    let abort = null;
    const texts = new Map();
    let lastPage = null; // what the last React run had rendered, for the preview

    function load(url) {
        if (!texts.has(url)) {
            const promise = fetch(url).then((response) => {
                // Web views serving files from their own scheme answer 0.
                if (!response.ok && response.status !== 0) throw new Error(`Couldn't load ${url} (${response.status})`);
                return response.text();
            });
            promise.catch(() => texts.delete(url));
            texts.set(url, promise);
        }
        return texts.get(url);
    }

    function sandbox(html, width, visible) {
        const element = document.createElement('iframe');
        element.setAttribute('sandbox', 'allow-scripts');
        element.setAttribute('aria-hidden', 'true');
        element.tabIndex = -1;
        element.style.cssText = visible ? '' : `position:fixed;left:-10000px;top:0;width:${width}px;height:600px;border:0;visibility:hidden`;
        element.srcdoc = html;
        return element;
    }

    function openFrame(kind) {
        if (!frames.has(kind)) {
            frames.set(kind, new Promise((resolve, reject) => {
                // A web view can refuse to load a frame without saying so.
                const timer = setTimeout(() => {
                    frames.delete(kind);
                    window.removeEventListener('message', element.listen);
                    element.remove();
                    reject(new Error("The runner's frame didn't load."));
                }, 10000);
                const element = sandbox(`<!doctype html><meta http-equiv="Content-Security-Policy" content="${HOST_POLICY}"><script>${HOST}<\/script>`, 10);
                element.listen = (event) => {
                    if (event.source !== element.contentWindow) return;
                    if (event.data?.hello) { clearTimeout(timer); resolve(element); }
                    else listeners.get(event.data?.worker)?.(event.data.message);
                };
                window.addEventListener('message', element.listen);
                document.body.appendChild(element);
            }));
        }
        return frames.get(kind);
    }

    /** Throws the frame away, in case a program took its process or its memory down with it. */
    function closeFrame(kind) {
        const opened = frames.get(kind);
        frames.delete(kind);
        if (kind === 'compile') compiler = null;
        opened?.then((element) => { window.removeEventListener('message', element.listen); element.remove(); });
    }

    const send = async (data) => (await openFrame(homes.get(data.worker))).contentWindow.postMessage(data, '*');

    async function startWorker(kind, sources, timeoutMs, what) {
        const name = `w${nextId++}`;
        homes.set(name, kind);
        await openFrame(kind);
        await new Promise((resolve, reject) => {
            const fail = (message) => { clearTimeout(timer); kill(name); closeFrame(kind); reject(new Error(message)); };
            const timer = setTimeout(() => fail(`${what} took too long to start.`), timeoutMs);
            listeners.set(name, (message) => {
                if (message.type === 'ready') { clearTimeout(timer); resolve(); }
                else if (message.type === 'failed') fail(message.message);
            });
            send({ type: 'start', worker: name, sources, untrusted: kind === 'run' });
        });
        return name;
    }

    function kill(name) {
        listeners.delete(name);
        send({ type: 'kill', worker: name }).finally(() => homes.delete(name));
    }

    function compilerWorker(options) {
        compiler ??= (async () => {
            const [typescript, compile, libs] = await Promise.all(['typescript.js', 'compile.js', 'typescript-libs.json']
                .map((file) => load(new URL(file, options.assetBase).href)));
            const name = await startWorker('compile', [typescript, '\n', compile], options.loadTimeoutMs, 'The compiler');
            await send({ type: 'post', worker: name, message: { type: 'libs', libs } });
            return name;
        })();
        compiler.catch(() => { compiler = null; });
        return compiler;
    }

    async function compile(language, files, options) {
        const name = await compilerWorker(options);
        return new Promise((resolve, reject) => {
            const done = (work) => { clearTimeout(timer); abort = null; listeners.delete(name); work(); };
            const restart = (message) => done(() => { closeFrame('compile'); reject(new Error(message)); });
            const timer = setTimeout(() => restart('Compiling took too long.'), options.loadTimeoutMs);
            abort = () => restart('Stopped.');
            listeners.set(name, (message) => {
                if (message.type === 'compiled') done(() => resolve(message));
                else if (message.type === 'failed') restart(message.message);
            });
            send({ type: 'post', worker: name, message: { type: 'compile', id: nextId++, language, files } });
        });
    }

    async function runModules(language, modules, input, options) {
        const files = language === 'React' ? ['react.js', 'run.js'] : ['run.js'];
        const sources = await Promise.all(files.map((file) => load(new URL(file, options.assetBase).href)));
        const name = await startWorker('run', sources.flatMap((s) => [s, '\n']), options.loadTimeoutMs, language);
        return new Promise((resolve) => {
            const streams = { stdout: '', stderr: '' };
            let started = performance.now();
            const finish = (status, exitCode, failure) => {
                clearTimeout(timer);
                abort = null;
                kill(name);
                if (status === 'TimedOut') closeFrame('run');
                resolve({
                    status, stdout: streams.stdout.toWellFormed(), stderr: streams.stderr.toWellFormed(), exitCode,
                    durationMs: Math.round(performance.now() - started),
                    diagnostics: failure?.line
                        ? [{ severity: 'Error', message: failure.message, line: failure.line, column: 1, code: null, file: failure.file }]
                        : [],
                });
            };
            const timer = setTimeout(() => finish('TimedOut', null), options.timeoutMs);
            abort = () => finish('RuntimeError', null);
            listeners.set(name, (message) => {
                if (message.type === 'started') started = performance.now();
                else if (message.type === 'output') {
                    const room = options.maxOutputChars - streams.stdout.length - streams.stderr.length;
                    if (room > 0) streams[message.stream === 'stderr' ? 'stderr' : 'stdout'] += String(message.text).slice(0, room);
                } else if (message.type === 'overflow') finish('OutputLimit', null);
                else if (message.type === 'page') { if (language === 'React') lastPage = message.html; }
                else if (message.type === 'done') finish(message.failure ? 'RuntimeError' : 'Success', message.failure ? 1 : 0, message.failure);
                else if (message.type === 'failed') { streams.stderr += message.message + '\n'; finish('RuntimeError', 1); }
            });
            send({
                type: 'post', worker: name,
                message: { type: 'run', language, modules, input, maxOutputChars: options.maxOutputChars },
            });
        });
    }

    // ---- HTML and CSS

    // A style sheet can't close its own element: it is written into the page as it is.
    const plainCss = (css) => css.replace(/<\/(?=style)/gi, '<\\/');

    /** The learner's page with its style sheet inlined and everything that could run or load taken out. */
    function page(files) {
        const html = files.find((f) => f.name.toLowerCase() === 'index.html')?.content ?? '';
        const parsed = new DOMParser().parseFromString(html, 'text/html'); // inert: nothing runs or loads
        parsed.querySelectorAll('script, noscript, template, meta[http-equiv], base, iframe, frame, object, embed, portal').forEach((e) => e.remove());
        const sheets = new Map(files.filter((f) => f.name.toLowerCase().endsWith('.css')).map((f) => [f.name.toLowerCase(), f.content]));
        parsed.querySelectorAll('link').forEach((link) => {
            const css = sheets.get((link.getAttribute('href') ?? '').replace(/^\.\//, '').toLowerCase());
            if (css !== undefined && /stylesheet/i.test(link.rel)) {
                const style = parsed.createElement('style');
                style.textContent = plainCss(css);
                link.replaceWith(style);
            } else {
                link.remove();
            }
        });
        return { head: parsed.head.innerHTML, body: parsed.body.outerHTML };
    }

    const policy = (nonce) => `default-src 'none'; style-src 'unsafe-inline'; img-src data:${nonce ? `; script-src 'nonce-${nonce}'` : ''}`;

    function documentFor(parts, nonce, script) {
        return `<!doctype html><html><head><meta charset="utf-8"><meta http-equiv="Content-Security-Policy" content="${policy(nonce)}">`
            + `${parts.head}</head>${parts.body}${script ? `<script nonce="${nonce}">${script}<\/script>` : ''}</html>`;
    }

    // Runs in the learner's page, which can't run a script of its own.
    const PROBE = `
        const clean = (t) => t.replace(/\\s+/g, ' ').trim();
        addEventListener('message', ({ data, source }) => {
            if (source !== parent) return;
            const out = [];
            let error = null;
            try {
                for (const raw of data.input.split('\\n')) {
                    const line = raw.trim();
                    const space = line.indexOf(' ');
                    const command = space < 0 ? line : line.slice(0, space);
                    const rest = space < 0 ? '' : line.slice(space + 1).trim();
                    const last = rest.lastIndexOf(' ');
                    const selector = rest.slice(0, last), name = rest.slice(last + 1);
                    if (command === 'text') { const e = document.querySelector(rest); out.push(e ? clean(e.textContent) : '(none)'); }
                    else if (command === 'count') out.push(String(document.querySelectorAll(rest).length));
                    else if (command === 'attr') out.push(document.querySelector(selector)?.getAttribute(name) ?? '(none)');
                    else if (command === 'style') { const e = document.querySelector(selector); out.push(e ? getComputedStyle(e).getPropertyValue(name) : '(none)'); }
                    else if (command === 'title') out.push(clean(document.title));
                }
            } catch (e) {
                error = String(e.message || e);
            }
            parent.postMessage({ out: out.join('\\n'), error }, '*');
        });
        addEventListener('load', () => parent.postMessage({ loaded: true }, '*'));
    `;

    function probePage(parts, input, options) {
        return new Promise((resolve) => {
            // "width 360" sets how wide the page is, for layouts that change with the screen.
            const width = Math.min(2000, Number(/^width (\d+)$/m.exec(input)?.[1] ?? 800));
            const nonce = crypto.getRandomValues(new Uint32Array(4)).join('');
            const element = sandbox(documentFor(parts, nonce, PROBE), width);
            const started = performance.now();
            const finish = (status, stdout, stderr) => {
                clearTimeout(timer);
                abort = null;
                window.removeEventListener('message', listen);
                element.remove();
                resolve({
                    status, stdout: stdout ? stdout.slice(0, options.maxOutputChars) + '\n' : '', stderr, diagnostics: [],
                    exitCode: status === 'Success' ? 0 : null, durationMs: Math.round(performance.now() - started),
                });
            };
            const listen = (event) => {
                if (event.source !== element.contentWindow) return;
                if (event.data?.loaded) element.contentWindow.postMessage({ input }, '*');
                else finish(event.data.error ? 'RuntimeError' : 'Success', String(event.data.out ?? ''), String(event.data.error ?? '').slice(0, 2000));
            };
            const timer = setTimeout(() => finish('TimedOut', '', ''), options.timeoutMs);
            abort = () => finish('RuntimeError', '', '');
            window.addEventListener('message', listen);
            document.body.appendChild(element);
        });
    }

    // ---- the runner

    const outcome = (status, runs, message, compilation = []) => ({ status, compilation, runs, message });

    async function run(language, files, inputs, given, since) {
        const options = { ...DEFAULTS, ...given };
        options.assetBase = new URL(String(options.assetBase || scriptBase).replace(/\/?$/, '/'), document.baseURI).href;
        const program = files.map((f) => ({ name: String(f.name), content: String(f.content) }));
        const list = inputs?.length ? inputs.map(String) : [''];
        const runs = [];
        lastPage = null;
        try {
            let compiled = null;
            let parts = null;
            if (language === 'Html') {
                parts = page(program);
            } else {
                compiled = await compile(language, program, options);
                if (!compiled.success) return outcome('CompileError', [], null, compiled.diagnostics);
            }
            for (const input of list) {
                if (since !== stops) break;
                const result = language === 'Html'
                    ? await probePage(parts, input, options)
                    : await runModules(language, compiled.modules, input, options);
                runs.push(result);
                if (result.status === 'TimedOut') break; // the rest would only hit the time limit again
            }
        } catch (error) {
            return outcome('Unavailable', runs, String(error?.message ?? error));
        }
        return outcome(runs.find((r) => r.status !== 'Success')?.status ?? 'Success', runs, null);
    }

    /** Shows the page, with no scripts at all: HTML as written, React as the last run left it. */
    function preview(host, language, files) {
        if (!host) return false;
        let parts;
        if (language === 'Html') {
            parts = page(files);
        } else if (language === 'React' && lastPage !== null) {
            const css = files.find((f) => f.name.toLowerCase().endsWith('.css'))?.content ?? '';
            parts = page([{ name: 'index.html', content: lastPage }]);
            parts.head = `<style>${plainCss(css)}</style>`;
        } else {
            return false;
        }
        let element = host.querySelector('iframe');
        if (!element) {
            element = document.createElement('iframe');
            element.setAttribute('sandbox', '');
            element.title = host.getAttribute('data-title') ?? '';
            host.appendChild(element);
        }
        // Nothing leads anywhere: a click in the preview mustn't load a page.
        parts.body = parts.body.replace(/\s(xlink:)?href\s*=\s*("[^"]*"|'[^']*'|[^\s>]+)/gi, '');
        element.srcdoc = documentFor(parts);
        return true;
    }

    function stop() {
        stops++;
        abort?.();
    }

    window.codeQuestRunners = window.codeQuestRunners || {};
    window.codeQuestRunners.web = {
        run: (language, files, inputs, options) => {
            const since = stops;
            const result = queue.then(() => run(language, files, inputs, options, since));
            queue = result.catch(() => { });
            return result;
        },
        preview,
        stop,
    };
})();
