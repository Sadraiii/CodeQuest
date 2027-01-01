// Publishes the C# runner (unless a folder is given), serves it, and exercises it in Chromium.
// Usage: node tools/runner-tests/csharp/test.js [published-folder]
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const http = require('node:http');
const os = require('node:os');
const path = require('node:path');
const { chromium } = require('playwright');

const dotnet = fs.existsSync(path.join(os.homedir(), '.dotnet/dotnet')) ? path.join(os.homedir(), '.dotnet/dotnet') : 'dotnet';
const types = { '.js': 'text/javascript', '.wasm': 'application/wasm', '.json': 'application/json', '.html': 'text/html' };

function serve(folder, mime) {
    const server = http.createServer((request, response) => {
        const url = decodeURIComponent(new URL(request.url, 'http://x').pathname);
        if (url === '/') {
            response.writeHead(200, { 'content-type': 'text/html' });
            return response.end('<!doctype html><script src="runner/codequest-csharp.js"></script>');
        }
        const file = path.join(folder, path.normalize(url.replace(/^\/runner\//, '/')));
        fs.readFile(file, (error, data) => {
            if (error) { response.writeHead(404); return response.end(); }
            response.writeHead(200, { 'content-type': mime(path.extname(file)) });
            response.end(data);
        });
    });
    return new Promise((resolve) => server.listen(0, '127.0.0.1', () => resolve(server)));
}

let failed = 0;
let passed = 0;
function check(name, ok, detail) {
    if (ok) { passed++; console.log(`ok   ${name}`); }
    else { failed++; console.log(`FAIL ${name}\n     ${JSON.stringify(detail)?.slice(0, 1500)}`); }
}

const normalize = (text) => text.replace(/\r\n?/g, '\n').split('\n').map((l) => l.trimEnd()).join('\n').replace(/\n+$/, '');

async function main() {
    let folder = process.argv[2];
    if (!folder) {
        folder = fs.mkdtempSync(path.join(os.tmpdir(), 'csr-'));
        execFileSync('sh', [path.join(__dirname, 'publish.sh'), folder], { stdio: 'inherit' });
    }
    const dumped = execFileSync(dotnet, ['run', '--project', path.join(__dirname, 'dump'), '-c', 'Release'], { encoding: 'utf8' });
    const tasks = JSON.parse(dumped.slice(dumped.indexOf('[')));

    const server = await serve(folder, (ext) => types[ext] ?? 'application/octet-stream');
    const browser = await chromium.launch();
    const page = await browser.newPage();
    page.on('pageerror', (e) => console.log('page error:', e.message));
    page.on('console', (m) => { if (m.type() === 'error') console.log('console:', m.text()); });
    await page.goto(`http://127.0.0.1:${server.address().port}/`);

    const run = (code, inputs, options) => page.evaluate(
        ([c, i, o]) => codeQuestRunners.csharp.run(c, i, { assetBase: 'runner/', ...o }), [code, inputs ?? [''], options ?? {}]);

    let started = Date.now();
    const status = await page.evaluate(() => codeQuestRunners.csharp.status({ assetBase: 'runner/' }));
    console.log(`boot ${Date.now() - started} ms: ${status.description}`);
    check('status', status.available, status);

    started = Date.now();
    let r = await run('Console.WriteLine("Hello, world!");');
    console.log(`first run ${Date.now() - started} ms`);
    check('hello world', r.status === 'Success' && r.runs[0].stdout === 'Hello, world!\n' && r.runs[0].exitCode === 0 && r.message === null, r);
    started = Date.now();
    await run('Console.WriteLine(1);');
    console.log(`warm run ${Date.now() - started} ms`);

    r = await run('var n = Console.ReadLine(); Console.WriteLine($"Hi {n}!"); Console.Write(Console.In.ReadToEnd());', ['Ada\nrest\n', 'Bo\n']);
    check('stdin, two inputs', r.runs.map((x) => x.stdout).join('|') === 'Hi Ada!\nrest\n|Hi Bo!\n', r);

    r = await run([
        { name: 'Program.cs', content: 'Console.WriteLine(Greeter.Hi(File.ReadAllText("name.txt")));' },
        { name: 'Greeter.cs', content: 'static class Greeter { public static string Hi(string n) => "Hi " + n + "!"; }' },
        { name: 'name.txt', content: 'Ada' },
    ]);
    check('several files', r.status === 'Success' && r.runs[0].stdout === 'Hi Ada!\n', r);

    r = await run([{ name: 'Program.cs', content: 'Greeter.Boom();' },
        { name: 'Greeter.cs', content: 'static class Greeter {\n    public static void Boom() => throw new Exception("no");\n}' }]);
    check('error in a second file', r.runs[0].diagnostics[0]?.file === 'Greeter.cs' && r.runs[0].diagnostics[0]?.line === 2, r);

    r = await run('class C { public static int N; }\nclass P { static void Main() { Console.WriteLine(++C.N); } }', ['', '']);
    check('fresh statics between runs', r.runs.map((x) => x.stdout).join('') === '1\n1\n', r);

    r = await run('int a = 1;\nint b = "x";');
    const error = r.compilation.find((d) => d.severity === 'Error');
    check('compile error line/column', r.status === 'CompileError' && r.runs.length === 0 && error.line === 2 && error.column === 9 && error.code === 'CS0029', r);

    r = await run('int unused = 1;\nConsole.WriteLine("x");');
    check('warning is reported', r.status === 'Success' && r.compilation[0]?.severity === 'Warning' && r.compilation[0].line === 1, r);

    r = await run('Console.WriteLine("before");\nint[] a = new int[1];\nConsole.WriteLine(a[5]);');
    let x = r.runs[0];
    check('exception line', r.status === 'RuntimeError' && x.stdout === 'before\n' && x.exitCode === 134 && x.stderr.startsWith('Unhandled exception. System.IndexOutOfRangeException') && x.diagnostics[0]?.line === 3, r);

    r = await run('class P\n{\n    static void F()\n    {\n        throw new InvalidOperationException("boom");\n    }\n    static void Main() => F();\n}');
    check('exception line in a method', r.runs[0].diagnostics[0]?.line === 5 && r.runs[0].diagnostics[0].message === 'System.InvalidOperationException: boom', r);

    r = await run('await Task.Delay(10);\nthrow new ArgumentException("later");');
    check('no host frames in traces', !/System\.Reflection|CodeQuest/.test(r.runs[0].stderr), r);
    console.log(r.runs[0].stderr.trimEnd().replace(/^/gm, '     | '));
    check('exception after await', r.runs[0].diagnostics[0]?.line === 2 && r.runs[0].exitCode === 134, r);

    r = await page.evaluate(async () => {
        const { csharp } = window.codeQuestRunners;
        const running = csharp.run('while (true) { }', ['', ''], { timeoutMs: 30000 });
        await new Promise((done) => setTimeout(done, 3000));
        const pressed = performance.now();
        csharp.stop();
        const stopped = await running;
        return { stopped, took: performance.now() - pressed };
    });
    check('stop ends the program', r.took < 1000 && r.stopped.runs.length === 0, r);

    r = await run('Console.WriteLine("start");\nwhile (true) { }', ['', ''], { timeoutMs: 1500 });
    check('infinite loop times out, later inputs skipped', r.status === 'TimedOut' && r.runs.length === 1 && r.runs[0].stdout === 'start\n' && r.runs[0].exitCode === null, r);
    started = Date.now();
    r = await run('Console.WriteLine("back");');
    console.log(`recovery after timeout ${Date.now() - started} ms`);
    check('recovers after timeout', r.runs[0]?.stdout === 'back\n', r);

    r = await run('await new TaskCompletionSource().Task;', [''], { timeoutMs: 1500 });
    check('task that never completes times out', r.status === 'TimedOut', r);

    r = await run('while (true) { try { Console.WriteLine("spam"); } catch { } }', ['', ''], { maxOutputChars: 1000 });
    check('output flood', r.status === 'OutputLimit' && r.runs.length === 2 && r.runs.every((y) => y.stdout.length === 1000 && y.status === 'OutputLimit' && y.exitCode === null), { status: r.status, n: r.runs.length, len: r.runs.map((y) => y.stdout.length) });

    r = await run('static async Task<int> F() { await Task.Delay(20); return 41; }\nvar all = await Task.WhenAll(F(), Task.Run(() => 1));\nConsole.WriteLine(all.Sum());\nreturn 0;');
    check('top-level await', r.status === 'Success' && r.runs[0].stdout === '42\n', r);

    r = await run('class P { static async Task<int> Main(string[] args) { await Task.Yield(); Console.WriteLine(args.Length); return 3; } }');
    check('async Task<int> Main', r.status === 'RuntimeError' && r.runs[0].stdout === '0\n' && r.runs[0].exitCode === 3, r);

    r = await run('namespace A.B { class Outer { class Inner { static async Task Main() { await Task.Delay(1); Console.Write("in"); } } } }');
    check('async Main in a nested type', r.runs[0]?.stdout === 'in', r);

    r = await run('_ = Task.Run(async () => { await Task.Delay(200); Console.WriteLine("stray"); });\nConsole.WriteLine("done");', ['', '']);
    check('background work does not leak into the next run', r.runs.length === 2 && r.runs.every((y) => y.stdout === 'done\n'), r);

    r = await run('var q = new[] { 5, 3, 8, 1 }.Where(n => n > 2).OrderBy(n => n);\nConsole.WriteLine(string.Join(",", q));\nConsole.WriteLine(3.5m + " " + 1.5);');
    check('LINQ and invariant culture', r.runs[0].stdout === '3,5,8\n5.0 1.5\n'.replace('5.0 ', '3.5 '), r);

    r = await run('using System.Text.Json;\nusing System.Text.RegularExpressions;\nusing System.Collections.Concurrent;\nConsole.WriteLine(JsonSerializer.Serialize(new R(1)));\nConsole.WriteLine(Regex.Replace("abc", "b", "x"));\nvar d = new ConcurrentDictionary<int,int>(); d[1] = 2; Console.WriteLine(d[1]);\nrecord R(int V);');
    check('JSON, regex, concurrent collections', r.runs[0]?.stdout === '{"V":1}\naxc\n2\n', r);

    r = await run('using static System.Console;\nClear();\nForegroundColor = ConsoleColor.Red;\nConsole.BackgroundColor = ConsoleColor.Blue;\nWriteLine("red");\nConsole.ResetColor();\nTitle = "t";');
    check('console colours and clear are harmless', r.status === 'Success' && r.runs[0].stdout === 'red\n', r);

    r = await run('Console.Write("a");\nEnvironment.Exit(3);\nConsole.Write("b");', ['', '']);
    check('Environment.Exit', r.runs.length === 2 && r.runs.every((y) => y.stdout === 'a' && y.exitCode === 3 && y.status === 'RuntimeError'), r);
    r = await run('Console.Write("a");\nawait Task.Delay(20);\nEnvironment.Exit(4);', ['', '']);
    check('Environment.Exit after await', r.runs.length === 2 && r.runs.every((y) => y.stdout === 'a' && y.exitCode === 4), r);
    r = await run('Environment.ExitCode = 2;');
    check('Environment.ExitCode', r.runs[0].exitCode === 2 && r.status === 'RuntimeError', r);
    r = await run('Environment.Exit(0);');
    check('Environment.Exit(0)', r.status === 'Success' && r.runs[0].exitCode === 0, r);

    r = await run('int F(int n) => F(n + 1) + 1;\nConsole.WriteLine(F(0));', [''], { timeoutMs: 10000 });
    check('runaway recursion', r.status === 'RuntimeError' && r.runs[0].stderr === 'Stack overflow.\n' && r.runs[0].exitCode === 134, r);

    r = await run('var l = new List<byte[]>();\nwhile (true) l.Add(new byte[10_000_000]);', [''], { timeoutMs: 15000 });
    check('runaway allocation', ['MemoryLimit', 'RuntimeError'].includes(r.status), r);
    console.log('     allocation ->', r.status, r.runs[0]?.stderr.slice(0, 120));

    r = await run('async void F() { await Task.Delay(10); throw new Exception("lost"); }\nF();\nawait Task.Delay(100);\nConsole.Write("after");', [''], { timeoutMs: 4000 });
    check('async void throw is reported', r.status === 'RuntimeError' && r.runs[0].stderr.startsWith('Unhandled exception.') && r.runs[0].exitCode === 134, r);

    r = await run('Console.WriteLine("still alive");');
    check('alive after crashes', r.runs[0]?.stdout === 'still alive\n', r);

    r = await page.evaluate(() => Promise.all(['1', '2'].map((n) => codeQuestRunners.csharp.run(`Console.Write(${n});`, [''], {}))));
    check('concurrent calls queue', r.map((y) => y.runs[0]?.stdout).join('') === '12', r);

    r = await run('class P { static List<byte[]> Kept = new(); static void Main() { while (true) Kept.Add(new byte[1_000_000]); } }', [''], { timeoutMs: 15000 });
    const hello = await run('Console.WriteLine("hi");');
    check('memory is free again after a MemoryLimit', r.status === 'MemoryLimit' && hello.status === 'Success' && hello.runs[0]?.stdout === 'hi\n', { r: r.status, hello });

    r = await run('class P { static byte[] Big = new byte[100_000_000]; static void Main() { Console.Write(Big.Length); } }', ['', '', '', '', ''], { timeoutMs: 15000 });
    check('large statics do not add up across inputs', r.status === 'Success' && r.runs.length === 5 && r.runs.every((y) => y.stdout === '100000000'), r);
    r = await run('Console.WriteLine("hi");');
    check('large statics do not add up across runs', r.status === 'Success' && r.runs[0]?.stdout === 'hi\n', r);

    const leave = `Console.Write($"{File.Exists("note.txt")} {Directory.Exists("d")} {File.Exists("/tmp/outside.txt")} {Environment.GetEnvironmentVariable("CQ") ?? "-"} {Environment.GetEnvironmentVariable("HOME") ?? "-"}");
File.WriteAllText("note.txt", "x");
Directory.CreateDirectory("d/e");
File.WriteAllText("d/e/f", "x");
Environment.SetEnvironmentVariable("CQ", "set");
Environment.SetEnvironmentVariable("HOME", "/elsewhere");`;
    r = await run(leave, ['', '']);
    check('files and environment are reset between inputs', r.status === 'Success' && r.runs[0].stdout.startsWith('False False False - ') && r.runs[1].stdout === r.runs[0].stdout && !r.runs[1].stdout.includes('/elsewhere'), r);
    await run('File.WriteAllText("/tmp/outside.txt", "x");');
    const again = await run(leave);
    check('nothing persists between runs', again.runs[0]?.stdout === r.runs[0].stdout, again);

    const cut = await page.evaluate(async () => {
        const o = await codeQuestRunners.csharp.run('Console.Write("ab\\U0001F600"); Console.Error.Write("e");', [''], { assetBase: 'runner/', maxOutputChars: 3 });
        return { status: o.status, wellFormed: o.runs[0].stdout.isWellFormed(), length: o.runs[0].stdout.length };
    });
    check('truncation leaves well-formed text', cut.status === 'OutputLimit' && cut.wellFormed && cut.length === 3, cut);

    r = await run('foreach (var c in "a\\U0001F600b") Console.Write(c);\nforeach (var c in "\\U0001F40D") Console.Error.Write(c);');
    check('surrogate pairs written one char at a time', r.runs[0]?.stdout === 'a\u{1F600}b' && r.runs[0].stderr === '\u{1F40D}', r);

    r = await run(`var raw = Console.OpenStandardOutput();
Console.Write("a ");
foreach (var b in System.Text.Encoding.UTF8.GetBytes("é\\U0001F600")) raw.WriteByte(b);
var fast = new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = false };
Console.SetOut(fast);
Console.Write(" b ");
Console.WriteLine("c");
fast.Flush();
using (var error = new StreamWriter(Console.OpenStandardError(256))) error.Write("oops");`, ['', '']);
    check('standard streams reach the output', r.status === 'Success' && r.runs.every((y) => y.stdout === 'a é\u{1F600} b c\n' && y.stderr === 'oops'), r);

    // A compiler that runs out of memory gets one more try in a new worker.
    const flaky = await browser.newPage();
    await flaky.addInitScript(() => {
        const Real = window.Worker;
        window.failCompiles = 0;
        window.Worker = function (url, options) {
            const worker = new Real(url, options);
            const post = worker.postMessage.bind(worker);
            worker.postMessage = (message) => {
                if (message.type !== 'job' || window.failCompiles <= 0) return post(message);
                window.failCompiles--;
                setTimeout(() => worker.onmessage({ data: { type: 'failed', message: 'System.OutOfMemoryException: Out of memory' } }));
            };
            return worker;
        };
    });
    await flaky.goto(`http://127.0.0.1:${server.address().port}/`);
    const retried = await flaky.evaluate(async () => {
        const go = () => codeQuestRunners.csharp.run('Console.Write("ok");', [''], { assetBase: 'runner/' });
        window.failCompiles = 1;
        const once = await go();
        window.failCompiles = 2;
        return { once, twice: await go() };
    });
    check('compile out of memory is retried once', retried.once.status === 'Success' && retried.once.runs[0]?.stdout === 'ok' && retried.twice.status === 'Unavailable', retried);
    await flaky.close();

    for (const pause of [4000, 0]) {
        const times = [];
        for (let i = 0; i < 5; i++) {
            await page.waitForTimeout(pause);
            started = Date.now();
            await run(`Console.WriteLine(${i});`);
            times.push(Date.now() - started);
        }
        console.log(`run latency ${pause ? 'after a ' + pause / 1000 + ' s pause' : 'back to back'}: ${times.join(', ')} ms`);
    }

    // Blocking is a known difference from the desktop: report, don't fail.
    for (const [name, code] of [
        ['Thread.Sleep', 'Thread.Sleep(50); Console.Write("ok");'],
        ['Task.Delay().Wait()', 'Task.Delay(50).Wait(); Console.Write("ok");'],
        ['new Thread', 'var t = new Thread(() => Console.Write("ok")); t.Start(); t.Join();'],
        ['Parallel.For', 'Parallel.For(0, 3, i => Console.Write(i));'],
        ['lock + completed .Result', 'var o = new object(); lock (o) { Console.Write(Task.FromResult("ok").Result); }'],
    ]) {
        r = await run(code, [''], { timeoutMs: 3000 });
        console.log(`info ${name}: ${r.status} ${JSON.stringify(r.runs[0]?.stdout)} ${r.runs[0]?.stderr.split('\n')[0] ?? ''}`);
    }

    // Every C# lesson has a task, and so has every C# forge challenge: none may be left out of the dump.
    const content = path.join(__dirname, '../../../src/CodeQuest.Infrastructure/Content');
    const lessons = ['csharp', 'blazor', 'rest-apis'].flatMap((track) => fs.readdirSync(path.join(content, 'Lessons', track))
        .filter((f) => f.endsWith('.md') && !f.endsWith('.da.md')).map((f) => `${track}.${f.slice(0, -3)}`));
    const challenges = fs.readdirSync(path.join(content, 'Challenges')).filter((f) => f !== 'ProjectCatalog.cs')
        .reduce((sum, f) => sum + (fs.readFileSync(path.join(content, 'Challenges', f), 'utf8').match(/CodeLanguage\.CSharp/g)?.length ?? 0), 0);
    const slugs = new Set(tasks.map((t) => t.slug));
    const missing = lessons.filter((l) => !slugs.has(l));
    check(`catalog has the expected C# tasks (${tasks.length})`, !missing.length && tasks.filter((t) => !t.slug.startsWith('project.')).length === lessons.length + challenges,
        { missing, lessons: lessons.length, challenges, dumped: tasks.length });

    // The app stops a run after 5 s, and a phone may be 3 times slower than the machine running this.
    const BUDGET_MS = 5000 / 3;
    let solved = 0;
    let slowest = 0;
    started = Date.now();
    for (const task of tasks) {
        r = await run(task.solution, task.tests.map((t) => t.input));
        const ok = r.status === 'Success' && r.runs.length === task.tests.length
            && task.tests.every((t, i) => normalize(r.runs[i].stdout) === t.expected);
        const longest = Math.max(0, ...r.runs.map((y) => y.durationMs));
        slowest = Math.max(slowest, longest);
        if (ok) solved++;
        check(`solution ${task.slug} (${task.tests.length} tests)`, ok && longest < BUDGET_MS, r);
        // The starter must compile on the phone too, and not already pass.
        const starter = await run(task.starter, task.tests.map((t) => t.input));
        const passes = starter.status === 'Success' && task.tests.every((t, i) => normalize(starter.runs[i].stdout) === t.expected);
        check(`starter ${task.slug} compiles and fails`, !['CompileError', 'Unavailable'].includes(starter.status) && !passes, starter);
    }
    console.log(`${solved}/${tasks.length} reference solutions pass, ${Date.now() - started} ms total, slowest run ${slowest} ms`);

    // A custom scheme may not label .wasm files properly, which rules out streaming instantiation.
    const plain = await serve(folder, (ext) => ext === '.js' ? 'text/javascript' : ext === '.html' ? 'text/html' : 'application/octet-stream');
    const other = await browser.newPage();
    await other.goto(`http://127.0.0.1:${plain.address().port}/`);
    r = await other.evaluate(() => codeQuestRunners.csharp.run('Console.Write("ok");', [''], { assetBase: 'runner/' }));
    check('boots when .wasm has the wrong MIME type', r.runs[0]?.stdout === 'ok', r);
    r = await other.evaluate(() => codeQuestRunners.csharp.run('Console.Write("x");', [''], { assetBase: 'missing/' }));
    check('missing assets give Unavailable', r.status === 'Unavailable' && typeof r.message === 'string', r);

    await browser.close();
    server.close();
    plain.close();
    console.log(`\n${passed} passed, ${failed} failed`);
    process.exit(failed ? 1 : 0);
}

main().catch((error) => { console.error(error); process.exit(1); });
