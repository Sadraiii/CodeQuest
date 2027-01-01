// Runs one compiled program with one input, then is thrown away. It lives in a worker inside a sandboxed
// frame, so it has no page, no storage and no network. For React, react.js is loaded before it.
'use strict';

(() => {
    const post = self.postMessage.bind(self);
    const nativeTimeout = self.setTimeout.bind(self);
    const nativeClear = self.clearTimeout.bind(self);

    let room = 20_000;
    let overflowed = false;
    let failure = null;
    let modules = [];

    function write(stream, text) {
        if (overflowed) return;
        if (text.length > room) {
            overflowed = true;
            post({ type: 'output', stream, text: text.slice(0, room) });
            post({ type: 'overflow' });
            return;
        }
        room -= text.length;
        post({ type: 'output', stream, text });
    }

    // ---- console.log, formatted the way Node formats it, so lessons can show real output

    const quote = (text) => `'${text.replace(/\\/g, '\\\\').replace(/\n/g, '\\n').replace(/'/g, "\\'")}'`;
    const key = (name) => /^[A-Za-z_$][\w$]*$/.test(name) ? name : quote(name);

    function format(value, depth, seen) {
        switch (typeof value) {
            case 'string': return depth === 0 ? value : quote(value);
            case 'number': return Object.is(value, -0) ? '-0' : String(value);
            case 'bigint': return `${value}n`;
            case 'symbol': return value.toString();
            case 'function': {
                const kind = /^class\b/.test(Function.prototype.toString.call(value)) ? 'class' : 'Function';
                return kind === 'class' ? `[class ${value.name || '(anonymous)'}]` : `[Function: ${value.name || '(anonymous)'}]`;
            }
            case 'undefined': return 'undefined';
            case 'boolean': return String(value);
        }
        if (value === null) return 'null';
        if (seen.has(value)) return '[Circular]';
        if (value instanceof Error) return depth === 0 ? `${value.name}: ${value.message}` : `[${value.name}: ${value.message}]`;
        if (value instanceof Date) return Number.isNaN(value.getTime()) ? 'Invalid Date' : value.toISOString();
        if (value instanceof RegExp) return String(value);
        if (value instanceof Promise) return 'Promise { <pending> }';
        if (depth > 2) return Array.isArray(value) ? '[Array]' : '[Object]';

        seen.add(value);
        let open, close, parts;
        if (Array.isArray(value)) {
            [open, close] = ['[', ']'];
            parts = value.slice(0, 100).map((item) => format(item, depth + 1, seen));
            if (value.length > 100) parts.push(`... ${value.length - 100} more items`);
        } else if (value instanceof Map) {
            [open, close] = [`Map(${value.size}) {`, '}'];
            parts = [...value].map(([k, v]) => `${format(k, depth + 1, seen)} => ${format(v, depth + 1, seen)}`);
        } else if (value instanceof Set) {
            [open, close] = [`Set(${value.size}) {`, '}'];
            parts = [...value].map((v) => format(v, depth + 1, seen));
        } else {
            const name = Object.getPrototypeOf(value)?.constructor?.name;
            [open, close] = [name && name !== 'Object' ? `${name} {` : '{', '}'];
            parts = Object.keys(value).map((k) => `${key(k)}: ${format(value[k], depth + 1, seen)}`);
        }
        seen.delete(value);

        if (parts.length === 0) return open + close;
        const line = `${open} ${parts.join(', ')} ${close}`;
        if (line.length <= 72 && !line.includes('\n')) return line;
        return `${open}\n${parts.map((p) => '  ' + p.replace(/\n/g, '\n  ')).join(',\n')}\n${close}`;
    }

    const print = (stream) => (...values) => write(stream, values.map((v) => format(v, 0, new Set())).join(' ') + '\n');
    const out = print('stdout');
    self.console = {
        log: out, info: out, debug: out, warn: print('stderr'), error: print('stderr'),
        table: (data) => out(data),
    };

    // ---- timers: the program has finished when none are left

    const timers = new Set();
    self.setTimeout = (callback, ms, ...args) => {
        const id = nativeTimeout(() => {
            timers.delete(id);
            guard(() => callback(...args));
        }, ms);
        timers.add(id);
        return id;
    };
    self.setInterval = (callback, ms, ...args) => {
        let id;
        const tick = () => nativeTimeout(() => {
            if (!timers.has(id)) return;
            guard(() => callback(...args));
            if (timers.has(id) && !failure) handles.set(id, tick());
        }, ms);
        id = tick();
        timers.add(id);
        handles.set(id, id);
        return id;
    };
    const handles = new Map(); // an interval's id -> the timeout that is waiting now
    self.clearTimeout = self.clearInterval = (id) => {
        timers.delete(id);
        nativeClear(handles.get(id) ?? id);
        handles.delete(id);
    };

    // ---- errors, pointed at the line the learner wrote

    const DIGITS = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/';

    /** The source line for a line of compiled code, from the source map's first segment on it. */
    function sourceLine(mappings, line) {
        let source = 0;
        const rows = mappings.split(';');
        let found = null;
        for (let row = 0; row < rows.length && row < line; row++) {
            for (const segment of rows[row].split(',')) {
                if (!segment) continue;
                const fields = [];
                let value = 0, shift = 0;
                for (const char of segment) {
                    const digit = DIGITS.indexOf(char);
                    value += (digit & 31) << shift;
                    if (digit & 32) { shift += 5; continue; }
                    fields.push(value & 1 ? -(value >>> 1) : value >>> 1);
                    value = shift = 0;
                }
                if (fields.length > 2) {
                    source += fields[2];
                    if (row === line - 1 && found === null) found = source + 1;
                }
            }
        }
        return found;
    }

    function locate(error) {
        const frame = /codequest\/([\w.-]+):(\d+):(\d+)/.exec(String(error?.stack ?? ''));
        if (!frame) return null;
        const module = modules.find((m) => m.name === frame[1]);
        const line = module && sourceLine(module.mappings, Number(frame[2]));
        return line ? { file: frame[1], line } : null;
    }

    function crash(error) {
        if (failure) return;
        const name = error instanceof Error ? `${error.name}: ${error.message}` : `Uncaught ${format(error, 1, new Set())}`;
        const at = locate(error);
        failure = { message: name, ...at };
        write('stderr', at ? `${name}\n    at ${at.file}:${at.line}\n` : `${name}\n`);
    }

    function guard(work) {
        try { work(); } catch (error) { crash(error); }
    }

    self.addEventListener?.('unhandledrejection', (event) => { event.preventDefault(); crash(event.reason); });
    self.addEventListener?.('error', (event) => { event.preventDefault(); crash(event.error ?? event.message); });

    const turn = () => new Promise((resolve) => nativeTimeout(resolve, 0));

    /** Waits until the program's own timers and promises are done. An endless one meets the time limit. */
    async function settle() {
        do {
            await turn();
            await turn();
        } while (timers.size && !failure);
    }

    // ---- modules

    function loader(libraries) {
        const loaded = new Map();
        return function require(request) {
            if (Object.hasOwn(libraries, request)) return libraries[request];
            if (request.endsWith('.css')) return {};
            const stem = request.replace(/^\.\//, '').replace(/\.(tsx?|jsx?)$/, '');
            const found = modules.find((m) => m.name.replace(/\.[^.]+$/, '') === stem);
            if (!found) throw new Error(`Cannot find module '${request}'`);
            if (!loaded.has(found.name)) {
                const module = { exports: {} };
                loaded.set(found.name, module);
                // On one line with the code's first line, so the line numbers stay true.
                const factory = (0, eval)(`(function (require, exports, module) {${found.code}\n})\n//# sourceURL=codequest/${found.name}`);
                factory(require, module.exports, module);
            }
            return loaded.get(found.name).exports;
        };
    }

    // ---- React: render <App /> and follow the test's instructions

    const clean = (text) => text.replace(/\s+/g, ' ').trim();

    function find(selector) {
        const element = cqDocument.getElementById('root').querySelector(selector);
        if (!element) throw new Error(`Nothing on the page matches ${selector}`);
        return element;
    }

    async function probe(line) {
        const space = line.indexOf(' ');
        const command = space < 0 ? line : line.slice(0, space);
        const rest = space < 0 ? '' : line.slice(space + 1).trim();
        const root = cqDocument.getElementById('root');
        if (command === 'click') {
            find(rest).dispatchEvent(new cqEvent('click', { bubbles: true, cancelable: true }));
            await settle();
        } else if (command === 'type') {
            const bar = rest.indexOf('|');
            const element = find(rest.slice(0, bar).trim());
            element.value = rest.slice(bar + 1).trim();
            CQReact.change(element);
            await settle();
        } else if (command === 'text') {
            const element = root.querySelector(rest);
            write('stdout', (element ? clean(element.textContent) : '(none)') + '\n');
        } else if (command === 'count') {
            write('stdout', root.querySelectorAll(rest).length + '\n');
        } else if (command === 'attr') {
            const at = rest.lastIndexOf(' ');
            write('stdout', (root.querySelector(rest.slice(0, at))?.getAttribute(rest.slice(at + 1)) ?? '(none)') + '\n');
        }
    }

    /** React's change handlers listen for 'input', and skip it unless the value really changed. */
    function changeHandler(element) {
        const props = Object.entries(element).find(([name]) => name.startsWith('__reactProps'))?.[1];
        const event = { target: element, currentTarget: element, preventDefault() { }, stopPropagation() { } };
        CQReact.ReactDOM.flushSync(() => {
            props?.onInput?.(event);
            props?.onChange?.(event);
        });
    }

    async function react(input) {
        CQReact.change = changeHandler;
        const require = loader(CQReact.modules);
        const app = require('./App');
        const App = app.default ?? app.App;
        if (typeof App !== 'function') throw new Error('App.jsx must export a component: export default function App()');
        const errors = [];
        const root = CQReact.ReactDOMClient.createRoot(cqDocument.getElementById('root'), {
            onUncaughtError: (error) => errors.push(error),
            onCaughtError: (error) => errors.push(error),
        });
        const check = () => { if (errors.length) throw errors[0]; };
        CQReact.ReactDOM.flushSync(() => root.render(CQReact.React.createElement(App)));
        await settle();
        check();
        for (const line of input.split('\n')) {
            if (!line.trim() || failure) continue;
            await probe(line.trim());
            check();
        }
        post({ type: 'page', html: cqDocument.getElementById('root').innerHTML });
    }

    self.onmessage = async ({ data }) => {
        if (data.type !== 'run') return;
        self.onmessage = null;
        room = data.maxOutputChars;
        modules = data.modules;
        const lines = data.input === '' ? [] : data.input.replace(/\n$/, '').split('\n');
        let next = 0;
        self.readLine = () => lines[next++];
        post({ type: 'started' });
        const started = performance.now();
        try {
            if (data.language === 'React') {
                await react(data.input);
            } else {
                loader({})('./main');
                await settle();
            }
        } catch (error) {
            crash(error);
        }
        await settle();
        post({ type: 'done', durationMs: performance.now() - started, failure });
    };

    post({ type: 'ready' });
})();
