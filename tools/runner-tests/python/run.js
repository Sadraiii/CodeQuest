// Tests the iPhone app's Python runner in Chromium.  Usage: node tools/runner-tests/python/run.js
// Needs Playwright with Chromium, and tools/mobile/fetch-pyodide.sh run first.
const fs = require('fs');
const http = require('http');
const path = require('path');
const assert = require('assert/strict');
const { chromium } = require('playwright');
const pythonTasks = require('./catalog');

const repo = path.resolve(__dirname, '../../..');
const root = path.join(repo, 'src/CodeQuest.Mobile/wwwroot/runner/python');
const TYPES = { '.js': 'text/javascript', '.mjs': 'text/javascript', '.wasm': 'application/wasm', '.json': 'application/json', '.html': 'text/html' };

// The same rule as ChallengeRules.OutputMatches.
const normalize = (text) => text.replace(/\r\n?/g, '\n').split('\n').map((l) => l.trimEnd()).join('\n').replace(/\n+$/, '');

async function main() {
    const requests = [];
    const server = http.createServer((req, res) => {
        const name = decodeURIComponent(new URL(req.url, 'http://x').pathname);
        requests.push(name);
        if (name === '/') { res.setHeader('Content-Type', 'text/html'); return res.end('<!doctype html><script src="/runner.js"></script>'); }
        const file = path.join(root, path.normalize(name));
        if (!file.startsWith(root) || !fs.existsSync(file) || !fs.statSync(file).isFile()) { res.statusCode = 404; return res.end(); }
        res.setHeader('Content-Type', TYPES[path.extname(file)] || 'application/octet-stream');
        fs.createReadStream(file).pipe(res);
    });
    await new Promise((r) => server.listen(0, '127.0.0.1', r));
    const origin = `http://127.0.0.1:${server.address().port}`;
    const browser = await chromium.launch();
    const context = await browser.newContext();
    const outside = [];
    await context.route('**/*', (route) => {
        if (route.request().url().startsWith(origin)) return route.continue();
        outside.push(route.request().url());
        return route.abort();
    });
    const page = await context.newPage();
    const consoleErrors = [];
    page.on('pageerror', (e) => consoleErrors.push(String(e)));
    await page.goto(origin);

    const run = (code, inputs = [''], options = {}) =>
        page.evaluate(([c, i, o]) => window.codeQuestRunners.python.run(c, i, o), [code, inputs, options]);
    const one = async (code, input = '', options) => (await run(code, [input], options)).runs[0];

    let passed = 0;
    const failures = [];
    const test = async (name, body) => {
        const started = Date.now();
        try { await body(); passed++; console.log(`ok   ${name} (${Date.now() - started} ms)`); }
        catch (e) { failures.push(name); console.log(`FAIL ${name}\n     ${e.message.split('\n').join('\n     ')}`); }
    };

    await test('status', async () => {
        const s = await page.evaluate(() => window.codeQuestRunners.python.status());
        assert.equal(s.available, true, s.description);
        assert.match(s.description, /^Python 3\./);
        console.log('     ' + s.description);
    });

    await test('several files', async () => {
        const files = [
            { name: 'main.py', content: 'import greeter\nprint(greeter.hi(open("name.txt").read()))' },
            { name: 'greeter.py', content: 'def hi(n):\n    return f"Hi {n}!"' },
            { name: 'name.txt', content: 'Ada' },
        ];
        assert.equal((await one(files)).stdout, 'Hi Ada!\n');
        // The next program's module of the same name is the one that runs.
        files[1].content = 'def hi(n):\n    return f"Yo {n}?"';
        assert.equal((await one(files)).stdout, 'Yo Ada?\n');
        files[1].content = 'def hi(n):\n    raise ValueError(n)';
        const failed = await one(files);
        assert.deepEqual([failed.diagnostics[0].file, failed.diagnostics[0].line], ['greeter.py', 2]);
    });

    await test('stop ends the program and the runner is ready again', async () => {
        const r = await page.evaluate(async () => {
            const { python } = window.codeQuestRunners;
            const running = python.run('while True:\n    pass', ['', ''], { timeoutMs: 30000 });
            await new Promise((done) => setTimeout(done, 500));
            const started = performance.now();
            python.stop();
            const stopped = await running;
            return { stopped, took: performance.now() - started, next: await python.run('print(1)', ['']) };
        });
        assert.ok(r.took < 1000, `took ${r.took} ms`);
        assert.equal(r.stopped.runs.length, 1);
        assert.equal(r.next.runs[0].stdout, '1\n');
    });

    await test('output, shape of the result, one run per input', async () => {
        const r = await run('print("hi", input())', ['a\n', 'b']);
        assert.equal(r.status, 'Success');
        assert.deepEqual(r.compilation, []);
        assert.equal(r.message, null);
        assert.deepEqual(r.runs.map((x) => x.stdout), ['hi a\n', 'hi b\n']);
        const { durationMs, ...rest } = r.runs[0];
        assert.equal(typeof durationMs, 'number');
        assert.deepEqual(rest, { status: 'Success', stdout: 'hi a\n', stderr: '', exitCode: 0, diagnostics: [] });
        assert.equal((await run('print(1)', [])).runs.length, 1);
    });

    await test('input(): prompt, sys.stdin, unicode, EOFError', async () => {
        assert.equal((await one('name = input("Name? ")\nprint(name)', 'Søren 🐍\n')).stdout, 'Name? Søren 🐍\n');
        assert.equal((await one('import sys\nprint(sys.stdin.read().split())', '1 2\n3\n')).stdout, "['1', '2', '3']\n");
        assert.equal((await one('for line in open(0): print(line.strip())', 'x\ny\n')).stdout, 'x\ny\n');
        const r = await one('input()\ninput()', 'only\n');
        assert.equal(r.status, 'RuntimeError');
        assert.equal(r.exitCode, 1);
        assert.equal(r.stderr, 'Traceback (most recent call last):\n  File "main.py", line 2, in <module>\n    input()\n    ~~~~~^^\nEOFError: EOF when reading a line\n');
        assert.deepEqual(r.diagnostics, [{ severity: 'Error', message: 'EOFError: EOF when reading a line', line: 2, column: 1, code: null }]);
    });

    await test('unread input does not leak into the next run', async () => {
        const r = await run('print(input())', ['first\nleftover\n', 'second\n']);
        assert.deepEqual(r.runs.map((x) => x.stdout), ['first\n', 'second\n']);
    });

    await test('tracebacks look like CPython, with no runner frames', async () => {
        const r = await one('def f(x):\n    return x / 0\n\nprint("before")\nf(1)\n');
        assert.equal(r.stdout, 'before\n');
        assert.match(r.stderr, /^Traceback \(most recent call last\):\n  File "main\.py", line 5, in <module>\n/);
        assert.match(r.stderr, /File "main\.py", line 2, in f\n    return x \/ 0\n/);
        assert.match(r.stderr, /ZeroDivisionError: division by zero\n$/);
        assert.doesNotMatch(r.stderr, /codequest|pyodide|<exec>/i);
        assert.equal(r.diagnostics[0].line, 2);
        const chained = await one('try:\n    int("x")\nexcept ValueError:\n    {}["k"]\n');
        assert.match(chained.stderr, /During handling of the above exception/);
        assert.doesNotMatch(chained.stderr, /codequest|pyodide/i);
    });

    await test('syntax and indentation errors', async () => {
        const r = await one('x = 1\nif x\n    print(x)\n');
        assert.equal(r.status, 'RuntimeError');
        assert.equal(r.stderr, '  File "main.py", line 2\n    if x\n        ^\nSyntaxError: expected \':\'\n');
        assert.deepEqual([r.diagnostics[0].line, r.diagnostics[0].message], [2, "SyntaxError: expected ':'"]);
        assert.match((await one('def f():\nreturn 1\n')).stderr, /IndentationError/);
    });

    await test('sys.exit, exit, os._exit', async () => {
        const codes = [['import sys\nsys.exit()', 0, ''], ['import sys\nsys.exit(3)', 3, ''], ['exit(2)', 2, ''],
            ['raise SystemExit("bye")', 1, 'bye\n'], ['import sys\nsys.exit(-1)', 255, ''], ['import os\nos._exit(4)', 4, '']];
        for (const [code, exit, stderr] of codes) {
            const r = await one('print("out")\n' + code);
            assert.equal(r.exitCode, exit, code + ' ' + r.stderr);
            assert.equal(r.status, exit === 0 ? 'Success' : 'RuntimeError', code);
            assert.equal(r.stderr, stderr, code);
            if (!code.includes('_exit')) assert.equal(r.stdout, 'out\n', code);
        }
        assert.equal((await one('print(1)')).stdout, '1\n');
    });

    await test('stderr, warnings, atexit, os.write', async () => {
        const r = await one('import sys, atexit, os, warnings\natexit.register(print, "last")\nprint("e", file=sys.stderr)\nwarnings.warn("careful")\nos.write(1, b"raw\\n")\nprint("first")');
        assert.equal(r.status, 'Success');
        assert.equal(r.stdout, 'raw\nfirst\nlast\n');
        assert.match(r.stderr, /^e\nmain\.py:4: UserWarning: careful/);
    });

    await test('globals, builtins, modules and files are fresh', async () => {
        await run('import builtins, math, sys, random, os\nx = 1\nbuiltins.print = None\nmath.pi = 3\nsys.setrecursionlimit(50)\nrandom.seed(1)\nos.environ["X"] = "1"\nopen("note.txt", "w").write("hi")\nopen("helper.py", "w").write("v = 1")');
        const r = await one('import math, sys, os\nprint("x" in globals(), round(math.pi, 2), sys.getrecursionlimit(), "X" in os.environ, os.path.exists("note.txt"), __name__)');
        assert.equal(r.stdout, 'False 3.14 1000 False False __main__\n', r.stderr);
        assert.match((await one('import helper')).stderr, /ModuleNotFoundError: No module named 'helper'/);
        // Within one call the folder is shared between inputs, as on the server.
        const shared = await run('import os\nprint(os.path.exists("seen"))\nopen("seen", "w").close()', ['', '']);
        assert.deepEqual(shared.runs.map((x) => x.stdout), ['False\n', 'True\n']);
    });

    await test('standard library: dataclasses, collections, json, asyncio', async () => {
        const code = `
import asyncio, json, time
from collections import Counter
from dataclasses import dataclass

@dataclass
class Hero:
    name: str

async def fetch(n):
    await asyncio.sleep(0.05 * n)
    print("got", n)
    return n

async def main():
    print(await asyncio.gather(fetch(2), fetch(1)))

asyncio.run(main())
print(Hero("Ada"), Counter("aab").most_common(1), json.dumps({"a": 1}))
start = time.time(); time.sleep(0.2); print(time.time() - start >= 0.19)
`;
        for (let i = 0; i < 2; i++) {
            const r = await one(code);
            assert.equal(r.stdout, "got 1\ngot 2\n[2, 1]\nHero(name='Ada') [('a', 2)] {\"a\": 1}\nTrue\n", r.stderr);
        }
    });

    await test('timeout kills the worker, later inputs are not run, next call works', async () => {
        const r = await run('import sys\nprint("start", flush=True)\nif input() == "loop":\n    while True: pass\n', ['ok', 'loop', 'ok'], { timeoutMs: 1000 });
        assert.equal(r.status, 'TimedOut');
        assert.deepEqual(r.runs.map((x) => x.status), ['Success', 'TimedOut']);
        assert.equal(r.runs[1].stdout, 'start\n');
        assert.equal(r.runs[1].exitCode, null);
        assert.ok(r.runs[1].durationMs >= 900 && r.runs[1].durationMs < 3000, String(r.runs[1].durationMs));
        assert.equal((await one('print("alive")')).stdout, 'alive\n');
        assert.equal((await one('import time\ntime.sleep(30)', '', { timeoutMs: 500 })).status, 'TimedOut');
    });

    await test('output limit', async () => {
        const r = await run('while True: print("x" * 99)', ['', ''], { maxOutputChars: 1000 });
        assert.equal(r.status, 'OutputLimit');
        assert.deepEqual(r.runs.map((x) => [x.status, x.stdout.length, x.exitCode]), [['OutputLimit', 1000, null], ['OutputLimit', 1000, null]]);
        const both = await one('import sys\nprint("a"*600, flush=True)\nprint("b"*600, file=sys.stderr)', '', { maxOutputChars: 1000 });
        assert.equal(both.status, 'OutputLimit');
        assert.equal(both.stdout.length + both.stderr.length, 1000);
        assert.equal((await one('print("x" * 999)', '', { maxOutputChars: 1000 })).status, 'Success');
    });

    await test('truncation leaves well-formed text', async () => {
        for (const stream of ['stdout', 'stderr']) {
            const cut = await page.evaluate(async (name) => {
                const o = await window.codeQuestRunners.python.run(`import sys\nprint("ab\\U0001F600", end="", file=sys.${name})`, [''], { maxOutputChars: 3 });
                return { status: o.status, length: o.runs[0][name].length, wellFormed: o.runs[0][name].isWellFormed() };
            }, stream);
            assert.deepEqual(cut, { status: 'OutputLimit', length: 3, wellFormed: true }, stream);
        }
    });

    await test('recursion errors', async () => {
        for (const code of ['def f(): f()\nf()', 'class A:\n    def __getattr__(self, n): return self.x\nA().y',
            'a = []\nfor i in range(100000): a = [a]\nprint(a)', 'import sys\nsys.setrecursionlimit(10**6)\ndef f(n): return f(n + 1)\nf(0)']) {
            const r = await one(code);
            assert.equal(r.status, 'RuntimeError', code + ' -> ' + r.status + ' ' + r.stderr.slice(-300));
            assert.match(r.stderr, /RecursionError/, code + r.stderr.slice(-300));
            assert.equal((await one('print(1)')).stdout, '1\n');
        }
        assert.equal((await one('def f(n): return 0 if n == 0 else 1 + f(n - 1)\nprint(f(900))')).stdout, '900\n');
    });

    await test('memory errors', async () => {
        for (const code of ['x = [0] * 10**8', 'x = []\nwhile True: x.append(bytearray(10**7))', 'x = bytearray(10**9)']) {
            const r = await one(code, '', { timeoutMs: 20000 });
            assert.equal(r.status, 'MemoryLimit', code + ' -> ' + r.status + ' ' + r.stderr.slice(-300));
            assert.equal(r.exitCode, null);
            assert.match(r.stderr, /MemoryError/);
            assert.equal((await one('print(len(bytearray(10**7)))')).stdout, '10000000\n');
        }
    });

    await test('pbkdf2_hmac matches CPython (RFC 7914 vectors and a two-block key)', async () => {
        const r = await one('import hashlib\nprint(hashlib.pbkdf2_hmac("sha256", b"passwd", b"salt", 1, 64).hex())\nprint(hashlib.pbkdf2_hmac("sha1", b"p" * 100, b"salt", 3).hex())');
        assert.equal(r.stdout, '55ac046e56e3089fec1691c22544b605f94185216dde0465e68b9d57c20dacbc49ca9cccf179b645991664b39d77ef317c71b845b1e30bd509112041d3a19783\n'
            + require('crypto').pbkdf2Sync('p'.repeat(100), 'salt', 3, 20, 'sha1').toString('hex') + '\n', r.stderr);
    });

    await test('JavaScript is out of reach of ordinary code', async () => {
        for (const name of ['js', 'pyodide_js', 'pyodide', 'pyodide.code', 'pyodide.ffi', '_pyodide', '_pyodide_core', 'ctypes', '_ctypes']) {
            const r = await one(`import ${name}`);
            assert.match(r.stderr, /ModuleNotFoundError: No module named '/, name + ' ' + r.stderr);
            assert.doesNotMatch(r.stderr, /codequest|_bootstrap/);
            assert.equal(r.diagnostics[0].line, 1);
        }
        const r = await one('import sys\nprint([m for m in sys.modules if m.split(".")[0] in ("js","pyodide_js","pyodide","_pyodide","_pyodide_core")])');
        assert.equal(r.stdout, '[]\n', r.stderr);
    });

    await test('even code that gets hold of JavaScript finds no network, storage or bridge', async () => {
        // A deliberate escape through gc, to check the second line of defence: the locked-down worker.
        // Two deliberate escapes: un-block the import, or climb from any JavaScript proxy to Function().
        const probe = `
import gc
check = 'return ["fetch","XMLHttpRequest","WebSocket","indexedDB","caches","Worker","postMessage","importScripts","BroadcastChannel","document","webkit","external","DotNet"].filter(n => typeof globalThis[n] !== "undefined").join(",") || "nothing"'
seen, stack = set(), gc.get_objects()
while stack:
    o = stack.pop()
    if id(o) in seen:
        continue
    seen.add(id(o))
    if type(o).__name__.startswith("Js"):
        try:
            print(o.constructor.constructor(check)())
            break
        except Exception:
            pass
    stack.extend(gc.get_referents(o))
else:
    print("no escape")
`;
        const r = await one(probe);
        assert.equal(r.status, 'Success', r.stderr);
        assert.match(r.stdout, /^(no escape|nothing)\n$/);
        console.log('     ' + r.stdout.trim());
    });

    await test('code that gets hold of JavaScript cannot build the code that would import()', async () => {
        const probe = `
import gc
url = input()
seen, stack, found = set(), gc.get_objects(), []
while stack:
    o = stack.pop()
    if id(o) in seen:
        continue
    seen.add(id(o))
    if type(o).__name__.startswith("Js"):
        found.append(o)
    stack.extend(gc.get_referents(o))
ran = set()
for o in found:
    for route, call in (
        ("constructor", lambda: o.constructor.constructor(f"return import('{url}')")()),
        ("prototype", lambda: o.constructor.constructor.prototype.constructor(f"return import('{url}')")()),
        ("setTimeout", lambda: o.setTimeout(f"import('{url}')", 0)),
    ):
        try:
            call()
            ran.add(route)
        except Exception:
            pass
print(len(found) > 0, sorted(ran))
`;
        const r = await one(probe, `${origin}/leak.mjs`);
        assert.equal(r.stdout, 'True []\n', r.stderr);
        await page.waitForTimeout(300);
        assert.ok(!requests.includes('/leak.mjs'), 'import() reached the server');
    });

    await test('parallel calls are queued', async () => {
        const [a, b] = await Promise.all([run('print("a")'), run('print("b")')]);
        assert.deepEqual([a.runs[0].stdout, b.runs[0].stdout], ['a\n', 'b\n']);
    });

    await test('falls back when blob workers are refused', async () => {
        const other = await context.newPage();
        await other.addInitScript(() => {
            const Real = window.Worker;
            window.Worker = function (url, options) {
                if (String(url).startsWith('blob:')) throw new Error('blob workers refused');
                return new Real(url, options);
            };
        });
        await other.goto(origin);
        const r = await other.evaluate(() => window.codeQuestRunners.python.run('print(2)', ['']));
        assert.equal(r.runs[0]?.stdout, '2\n', r.message);
        await other.close();
    });

    await test('falls back to XMLHttpRequest when fetch() is refused', async () => {
        const other = await context.newPage();
        await other.addInitScript(() => { window.fetch = () => Promise.reject(new TypeError('unsupported scheme')); });
        await other.goto(origin);
        const r = await other.evaluate(() => window.codeQuestRunners.python.run('print(3)', ['']));
        assert.equal(r.runs[0]?.stdout, '3\n', r.message);
        await other.close();
    });

    await test('missing files report Unavailable', async () => {
        const r = await run('print(1)', [''], { assetBase: '/nowhere/' });
        assert.equal(r.status, 'Unavailable');
        assert.deepEqual(r.runs, []);
        assert.ok(r.message);
        const s = await page.evaluate(() => window.codeQuestRunners.python.status({ assetBase: '/nowhere/' }));
        assert.equal(s.available, false);
        assert.equal((await one('print(4)')).stdout, '4\n');
    });

    const tasks = pythonTasks(repo);
    await test(`catalog has the expected Python tasks (${tasks.length})`, async () => {
        const lessons = fs.readdirSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Lessons/python'))
            .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => 'python.' + f.slice(0, -3));
        const challenges = ['ChallengeCatalog.cs', 'ChallengeCatalog.BugHunts.cs'].reduce((sum, file) =>
            sum + fs.readFileSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Challenges', file), 'utf8').match(/CodeLanguage\.Python/g).length, 0);
        assert.deepEqual(tasks.filter((t) => t.slug.startsWith('python.')).map((t) => t.slug).sort(), lessons.sort());
        const security = fs.readdirSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Lessons/cybersecurity'))
            .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => 'cybersecurity.' + f.slice(0, -3));
        assert.deepEqual(tasks.filter((t) => t.slug.startsWith('cybersecurity.')).map((t) => t.slug).sort(), security.sort());
        const learning = fs.readdirSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Lessons/machine-learning'))
            .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => 'machine-learning.' + f.slice(0, -3));
        assert.deepEqual(tasks.filter((t) => t.slug.startsWith('machine-learning.')).map((t) => t.slug).sort(), learning.sort());
        const algorithms = fs.readdirSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Lessons/algorithms'))
            .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => 'algorithms.' + f.slice(0, -3));
        assert.deepEqual(tasks.filter((t) => t.slug.startsWith('algorithms.')).map((t) => t.slug).sort(), algorithms.sort());
        const architecture = fs.readdirSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Lessons/architecture'))
            .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => 'architecture.' + f.slice(0, -3));
        assert.deepEqual(tasks.filter((t) => t.slug.startsWith('architecture.')).map((t) => t.slug).sort(), architecture.sort());
        const sql = fs.readdirSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Lessons/sql'))
            .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => 'sql.' + f.slice(0, -3));
        assert.deepEqual(tasks.filter((t) => t.slug.startsWith('sql.')).map((t) => t.slug).sort(), sql.sort());
        const networking = fs.readdirSync(path.join(repo, 'src/CodeQuest.Infrastructure/Content/Lessons/networking'))
            .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => 'networking.' + f.slice(0, -3));
        assert.deepEqual(tasks.filter((t) => t.slug.startsWith('networking.')).map((t) => t.slug).sort(), networking.sort());
        assert.equal(tasks.length, lessons.length + security.length + learning.length + algorithms.length + architecture.length + networking.length + sql.length + challenges
            + tasks.filter((t) => t.slug.startsWith('project.')).length);
    });
    // The app stops a run after 5 s, and a phone may be 3 times slower than the machine running this.
    const BUDGET_MS = 5000 / 3;
    let cases = 0;
    let slowest = 0;
    for (const task of tasks) {
        await test(`${task.slug}: solution passes ${task.tests.length} test(s), starter fails`, async () => {
            const inputs = task.tests.map((t) => t.input);
            const solution = await run(task.solution, inputs);
            assert.equal(solution.status, 'Success', JSON.stringify(solution));
            solution.runs.forEach((r, i) => assert.equal(normalize(r.stdout), normalize(task.tests[i].expected), `test ${i + 1}`));
            assert.equal(solution.runs.length, inputs.length);
            cases += inputs.length;
            const longest = Math.max(...solution.runs.map((r) => r.durationMs));
            slowest = Math.max(slowest, longest);
            assert.ok(longest < BUDGET_MS, `a run took ${longest} ms, too close to the 5 s limit for a phone`);
            const starter = await run(task.starter, inputs);
            assert.ok(!starter.runs.some((r) => r.stderr.includes('ModuleNotFoundError')), 'starter imports a module the app lacks');
            assert.ok(starter.status !== 'Success' || starter.runs.some((r, i) => normalize(r.stdout) !== normalize(task.tests[i].expected)), 'starter passed');
        });
    }

    await test('nothing went to the network, no page errors', async () => {
        assert.deepEqual(outside, []);
        assert.deepEqual(consoleErrors, []);
    });

    await browser.close();
    server.close();
    console.log(`\n${passed} passed, ${failures.length} failed; ${tasks.length} catalog tasks, ${cases} solution test cases matched, slowest run ${slowest} ms`);
    process.exit(failures.length ? 1 : 0);
}

main().catch((e) => { console.error(e); process.exit(1); });
