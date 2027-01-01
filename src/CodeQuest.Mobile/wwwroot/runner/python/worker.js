// Module worker that hosts Pyodide. runner.js hands it every file as bytes, which Pyodide reads from memory;
// only the two scripts are imported by URL, in a web view that refuses blob modules.
// Messages out are untrusted by design (learner code runs here).
const BASE = 'https://pyodide.invalid/';
const TYPES = { 'pyodide.asm.wasm': 'application/wasm', 'python_stdlib.zip': 'application/zip', 'pyodide-lock.json': 'application/json' };

const send = self.postMessage.bind(self);
let pyodide = null;
let runner = null;
let current = null; // the run in progress
let memoryLimit = Infinity;
let memoryRefused = false;

function serveFromMemory(files) {
    const networkFetch = self.fetch;
    self.fetch = (input, init) => {
        const url = String(input && input.url !== undefined ? input.url : input);
        if (!url.startsWith(BASE)) return networkFetch.call(self, input, init);
        const name = url.slice(BASE.length);
        if (!files[name]) return Promise.resolve(new Response(null, { status: 404 }));
        return Promise.resolve(new Response(files[name], { status: 200, headers: { 'Content-Type': TYPES[name] } }));
    };
}

// Refuse to grow Python's heap past the limit: allocation then fails with MemoryError, long before
// iOS would kill the whole web view.
function capMemory() {
    const grow = WebAssembly.Memory.prototype.grow;
    WebAssembly.Memory.prototype.grow = function (pages) {
        if (this.buffer.byteLength + pages * 65536 > memoryLimit) {
            memoryRefused = true;
            throw new RangeError('Memory limit');
        }
        return grow.call(this, pages);
    };
}

async function importScript(bytes, url) {
    const blob = URL.createObjectURL(new Blob([bytes], { type: 'text/javascript' }));
    try {
        return await import(blob);
    } catch (error) {
        if (!url) throw error;
        return await import(url); // a web view that refuses blob modules
    } finally {
        URL.revokeObjectURL(blob);
    }
}

const TIMERS = ['setTimeout', 'setInterval'];

// A timer given a string runs it as code. Done before Pyodide takes its own references to them.
function guardTimers() {
    for (const name of TIMERS) {
        const timer = self[name].bind(self);
        const guarded = (callback, ...rest) => {
            if (typeof callback !== 'function') throw new TypeError(`${name} needs a function`);
            return timer(callback, ...rest);
        };
        for (let target = self; target && target !== Object.prototype; target = Object.getPrototypeOf(target)) {
            if (target === self || Object.prototype.hasOwnProperty.call(target, name)) {
                Object.defineProperty(target, name, { value: guarded, configurable: false, writable: false });
            }
        }
    }
}

// import() is syntax, so it can't be deleted like the names below. Code that reaches JavaScript from Python
// could only call it from text it compiles, so take away eval and every function constructor.
function refuseCodeFromText() {
    const refuse = function () { throw new Error('Running JavaScript from text is not allowed here'); };
    refuse.prototype = Function.prototype; // instanceof Function keeps working
    for (const sample of [function () {}, async function () {}, function* () {}, async function* () {}]) {
        Object.defineProperty(Object.getPrototypeOf(sample), 'constructor', { value: refuse, configurable: false, writable: false });
    }
    for (const name of ['Function', 'eval']) Object.defineProperty(self, name, { value: refuse, configurable: false, writable: false });
}

// Take away the ways out of the worker that ordinary JavaScript has. A second line of defence behind the
// import blocker in harness.py, not a sandbox: there is no DOM and no native bridge in a worker to begin with.
function lockDown() {
    refuseCodeFromText();
    const names = ['fetch', 'XMLHttpRequest', 'WebSocket', 'WebSocketStream', 'WebTransport', 'EventSource', 'importScripts',
        'indexedDB', 'caches', 'BroadcastChannel', 'Worker', 'SharedWorker', 'postMessage', 'close', 'RTCPeerConnection'];
    for (let target = self; target && target !== Object.prototype; target = Object.getPrototypeOf(target)) {
        for (const name of names) {
            if (!Object.prototype.hasOwnProperty.call(target, name)) continue;
            try { delete target[name]; } catch { /* not configurable */ }
            if (Object.prototype.hasOwnProperty.call(target, name)) {
                try { Object.defineProperty(target, name, { value: undefined, configurable: false, writable: false }); } catch { /* leave it */ }
            }
        }
    }
    try { Object.defineProperty(self.navigator, 'storage', { value: undefined }); } catch { /* absent */ }
}

function write(stream, buffer) {
    const run = current;
    if (!run) return buffer.length; // boot messages
    if (run.over) return buffer.length;
    const text = run.decoders[stream].decode(buffer.slice(), { stream: true });
    const room = run.limit - run.length;
    if (text.length > room) {
        run.over = true;
        if (room > 0) send({ type: 'output', id: run.id, stream, text: text.slice(0, room) });
        send({ type: 'overflow', id: run.id });
        for (;;) { /* runner.js terminates this worker, which is the only sure way to stop the program */ }
    }
    run.length += text.length;
    if (text) send({ type: 'output', id: run.id, stream, text });
    return buffer.length;
}

async function init(message) {
    memoryLimit = message.memoryLimitMb * 1024 * 1024;
    const { files, urls } = message;
    serveFromMemory(files);
    capMemory();
    guardTimers();
    const { loadPyodide } = await importScript(files['pyodide.mjs'], urls['pyodide.mjs']);
    const asm = await importScript(files['pyodide.asm.mjs'], urls['pyodide.asm.mjs']);
    pyodide = await loadPyodide({
        indexURL: BASE,
        lockFileContents: new TextDecoder().decode(files['pyodide-lock.json']),
        createPyodideModule: asm.default,
        // What `import js` would see: nothing but the timers Pyodide itself uses.
        jsglobals: Object.assign(Object.create(null), {
            setTimeout: self.setTimeout.bind(self), clearTimeout: self.clearTimeout.bind(self), Object,
        }),
        env: { HOME: '/home/pyodide', PYTHONINSPECT: '' },
    });
    pyodide.setStdout({ write: (b) => write('stdout', b), isatty: false });
    pyodide.setStderr({ write: (b) => write('stderr', b), isatty: false });
    pyodide.setStdin({
        isatty: false,
        read: (buffer) => {
            if (!current) return 0;
            const n = Math.min(buffer.length, current.stdin.length - current.offset);
            buffer.set(current.stdin.subarray(current.offset, current.offset + n));
            current.offset += n;
            return n;
        },
    });
    const scope = pyodide.toPy({});
    pyodide.runPython(new TextDecoder().decode(files['harness.py']), { globals: scope, filename: '<codequest>' });
    runner = scope.get('_codequest_run');
    scope.destroy();
    const version = pyodide.runPython('import platform; platform.python_version()', { globals: pyodide.toPy({}) });
    lockDown();
    send({ type: 'ready', description: `Python ${version} (Pyodide ${pyodide.version})` });
}

function run(message) {
    current = {
        id: message.id, limit: message.maxOutputChars, length: 0, over: false, offset: 0,
        stdin: new TextEncoder().encode(message.input),
        decoders: { stdout: new TextDecoder(), stderr: new TextDecoder() },
    };
    memoryRefused = false;
    let exitCode = 1;
    let fatal = null;
    send({ type: 'started', id: message.id });
    const started = performance.now();
    try {
        exitCode = runner(JSON.stringify(message.files), message.fresh);
    } catch (error) {
        // The interpreter itself gave up (stack overflow, os._exit, abort). This worker is done for.
        const exit = /Program terminated with exit\((\d+)\)/.exec(String(error && error.message || error));
        if (exit) {
            exitCode = Number(exit[1]); // os._exit
            fatal = { stderr: '' };
        } else {
            const text = String(error);
            fatal = {
                stderr: /call stack|recursion|stack overflow/i.test(text) ? 'RecursionError: maximum recursion depth exceeded\n'
                    : /memory/i.test(text) || memoryRefused ? 'MemoryError\n'
                        : 'Fatal Python error: the interpreter stopped unexpectedly\n',
            };
        }
    }
    const durationMs = performance.now() - started;
    send({ type: 'done', id: message.id, exitCode, durationMs, fatal: fatal && fatal.stderr, recycle: fatal !== null || memoryRefused });
    current = null;
}

self.onmessage = (event) => {
    const message = event.data;
    if (message.type === 'init') {
        init(message).catch((error) => send({ type: 'failed', message: String(error && error.message || error) }));
    } else if (message.type === 'run') {
        run(message);
    }
};
