// Runs the web languages in a real browser with the app's own runner: every JavaScript, TypeScript, HTML and
// React task (the solution must pass, the starter must not) and a few checks of the limits and the sandbox.
// Reads the tasks straight from the C# catalogs, so it needs Node and Chromium but no .NET SDK.
//   node test.js                 every task
//   node test.js javascript      only tasks whose slug starts with this
//   node test.js --run TypeScript file.ts [input]    runs one file and prints what came out
const fs = require('node:fs');
const http = require('node:http');
const path = require('node:path');
const { chromium } = require('playwright');
const { parser } = require('../python/catalog.js');

const repo = path.resolve(__dirname, '../../..');
const root = path.join(repo, 'src/CodeQuest.Web/wwwroot');
const content = path.join(repo, 'src/CodeQuest.Infrastructure/Content');
const ENTRY = { JavaScript: 'main.js', TypeScript: 'main.ts', Html: 'index.html', React: 'App.jsx' };
const TRACKS = { javascript: 'JavaScript', 'html-css': 'Html', react: 'React' };

function tasks() {
    const found = [];
    const folder = path.join(content, 'Exercises');
    for (const file of fs.readdirSync(folder).filter((f) => /\.(JavaScript|HtmlCss|React)\d*\.cs$/.test(f))) {
        const source = fs.readFileSync(path.join(folder, file), 'utf8').replace(/\r\n/g, '\n');
        const p = parser(source);
        for (const match of source.matchAll(/\bTask\(\s*"(javascript|html-css|react)"/g)) {
            const { args: a, set = {} } = p.withAt(match.index);
            const language = set.Language ? set.Language.split('.')[1] : TRACKS[a[0]];
            const main = set.FileName ?? ENTRY[language];
            const others = set.Files ?? [];
            const program = (code, finished) => [{ name: main, content: code },
                ...others.map((f) => ({ name: f.args[0], content: (finished && f.set?.Solution) || f.args[1] }))];
            const pieces = set.Pieces?.args;
            found.push({
                slug: `${a[0]}.${a[1]}`, language, difficulty: a[3].split('.')[1], file,
                starter: program(a[5], false), solution: program(a[6], true), solutionText: a[6],
                composed: pieces ? pieces[0].replace(/[«»]/g, '') : null,
                tests: a[8].map((t) => ({ input: t.args[0], expected: t.args[1], hidden: t.call === 'Hide' })),
            });
        }
    }
    const source = fs.readFileSync(path.join(content, 'Challenges/ChallengeCatalog.WebBugHunts.cs'), 'utf8').replace(/\r\n/g, '\n');
    const p = parser(source);
    for (const match of source.matchAll(/\bnew\(\s*"fix-/g)) {
        const a = p.at(match.index).args;
        const language = a[2].split('.')[1];
        found.push({
            slug: `${a[3]}.${a[0]}`, language, difficulty: a[4].split('.')[1],
            starter: [{ name: ENTRY[language], content: a[7] }], solution: [{ name: ENTRY[language], content: a[8] }],
            solutionText: a[8], composed: null, hunt: true,
            tests: a[10].map((t) => ({ input: t.args[0], expected: t.args[1], hidden: t.args.length > 2 })),
        });
    }
    // Projects: each step starts from the solution of the step before.
    const projects = parser(fs.readFileSync(path.join(content, 'Challenges/ProjectCatalog.cs'), 'utf8').replace(/\r\n/g, '\n'));
    const text = fs.readFileSync(path.join(content, 'Challenges/ProjectCatalog.cs'), 'utf8').replace(/\r\n/g, '\n');
    for (const match of text.matchAll(/\bProject\(\s*"[\w-]+",\s*"[\w-]+",\s*CodeLanguage\.(JavaScript|TypeScript|Html|React)\b/g)) {
        const a = projects.at(match.index).args;
        const language = match[1];
        const file = (code) => [{ name: ENTRY[language], content: code }];
        a[6].forEach(({ args: step }, i) => found.push({
            slug: `project.${a[0]}.${i + 1}`, language, difficulty: 'Intermediate', composed: null,
            starter: file(i === 0 ? a[5] : a[6][i - 1].args[2]), solution: file(step[2]),
            tests: step[4].map((t) => ({ input: t.args[0], expected: t.args[1], hidden: t.args.some((x) => x?.name === 'Hidden') })),
        }));
    }

    // The side quests and secret rooms of the bigger world: Quest(slug, title, language, track, ...) and Secret(title, language, track, ...).
    const world = path.join(content, 'World');
    for (const file of fs.readdirSync(world).filter((f) => /\.(JavaScript|HtmlCss|React)\.cs$/.test(f))) {
        const source = fs.readFileSync(path.join(world, file), 'utf8').replace(/\r\n/g, '\n');
        const p = parser(source);
        for (const match of source.matchAll(/^ {8}(Quest|Secret)\("/gm)) {
            const { args } = p.withAt(match.index);
            const [slug, , language, track, difficulty, , starter, solution, , tests] = match[1] === 'Quest' ? args : ['secret', ...args.slice(0, 3), 'Difficulty.Advanced', ...args.slice(3)];
            const name = language.split('.')[1];
            found.push({
                slug: `${track}.world.${slug}`, language: name, difficulty: difficulty.split('.')[1], file, world: true,
                starter: [{ name: ENTRY[name], content: starter }], solution: [{ name: ENTRY[name], content: solution }], solutionText: solution, composed: null,
                tests: tests.map((t) => ({ input: t.args[0], expected: t.args[1], hidden: t.args.some((a) => a.name === 'Hidden') })),
            });
        }
    }
    return found;
}

const normalize = (text) => text.replace(/\r\n/g, '\n').split('\n').map((l) => l.trimEnd()).join('\n').replace(/\n+$/, '');

async function open() {
    let hits = 0;
    const server = http.createServer((request, response) => {
        if (request.url.startsWith('/hit')) { hits++; return response.end(); }
        if (request.url === '/') {
            response.setHeader('content-type', 'text/html');
            return response.end('<!doctype html><body><script src="/runner/web/runner.js"></script>');
        }
        const file = path.join(root, path.normalize(request.url.split('?')[0]));
        if (!file.startsWith(root) || !fs.existsSync(file)) { response.statusCode = 404; return response.end(); }
        response.setHeader('content-type', file.endsWith('.js') ? 'text/javascript' : 'application/json');
        fs.createReadStream(file).pipe(response);
    });
    await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
    const browser = await chromium.launch();
    const page = await browser.newPage();
    await page.goto(`http://127.0.0.1:${server.address().port}/`);
    const base = `http://127.0.0.1:${server.address().port}`;
    return {
        base, page, hits: () => hits,
        run: (language, files, inputs, options = {}) => page.evaluate(([a, b, c, d]) => codeQuestRunners.web.run(a, b, c, d), [language, files, inputs, options]),
        close: async () => { await browser.close(); server.close(); },
    };
}

const describe = (outcome) => [outcome.status, outcome.message ?? '',
    ...outcome.compilation.map((d) => `${d.file}:${d.line} ${d.message}`),
    ...outcome.runs.map((r) => `stdout=${JSON.stringify(r.stdout)} stderr=${JSON.stringify(r.stderr)}`)].join('\n      ');

const passes = (outcome, tests) => outcome.status === 'Success' && outcome.runs.length === tests.length
    && tests.every((t, i) => normalize(outcome.runs[i].stdout) === normalize(t.expected));

async function main() {
    const [first, ...rest] = process.argv.slice(2);
    const runner = await open();
    let failures = 0;
    const fail = (message) => { failures++; console.log(`FAIL ${message}`); };
    try {
        if (first === '--run') {
            const [language, file, input = ''] = rest;
            const files = [{ name: ENTRY[language], content: fs.readFileSync(file, 'utf8') }];
            console.log(describe(await runner.run(language, files, [input.replace(/\\n/g, '\n')])));
            return;
        }

        const chosen = tasks().filter((t) => !first || t.slug.startsWith(first));
        for (const task of chosen) {
            const inputs = task.tests.map((t) => t.input);
            const solved = await runner.run(task.language, task.solution, inputs);
            if (!passes(solved, task.tests)) { fail(`${task.slug}: the solution doesn't pass\n      ${describe(solved)}`); }
            const started = await runner.run(task.language, task.starter, inputs);
            if (passes(started, task.tests)) { fail(`${task.slug}: the starter already passes`); }
            if (!task.tests.some((t) => !t.hidden) || (task.tests.some((t) => t.input) && !task.tests.some((t) => t.hidden))) {
                fail(`${task.slug}: needs a visible and a hidden test`);
            }
            if (task.difficulty === 'Beginner' && !task.hunt && !task.world && task.composed === null) { fail(`${task.slug}: a beginner task needs Pieces`); }
            if (task.composed !== null && task.composed !== task.solutionText) { fail(`${task.slug}: the pieces don't spell the solution`); }
        }

        if (!first) {
            const one = (language, code, options) => runner.run(language, [{ name: ENTRY[language], content: code }], [''], options);
            const expect = async (name, language, code, status, output, options) => {
                const outcome = await one(language, code, options);
                if (outcome.status !== status || (output !== undefined && normalize(outcome.runs[0]?.stdout ?? '') !== output)) {
                    fail(`${name}\n      ${describe(outcome)}`);
                }
            };
            await expect('an endless loop is stopped', 'JavaScript', 'while (true) {}', 'TimedOut', '', { timeoutMs: 1000 });
            await expect('endless output is cut off', 'JavaScript', 'for (;;) console.log("x")', 'OutputLimit', undefined, { maxOutputChars: 100 });
            await expect('a type error stops TypeScript', 'TypeScript', 'const n: number = "a";', 'CompileError');
            await expect('no network', 'JavaScript', 'fetch("/runner/web/run.js").then(() => console.log("reached"), () => console.log("blocked"));', 'Success', 'blocked');
            await expect('no storage', 'JavaScript', 'try { indexedDB.open("x"); console.log("open"); } catch { console.log("blocked"); }', 'Success', 'blocked');
            await expect('no origin and no page', 'JavaScript', 'console.log(self.origin, typeof document, typeof localStorage);', 'Success', 'null undefined undefined');
            await expect('no scripts from elsewhere', 'JavaScript', 'try { importScripts("http://127.0.0.1:1/x.js"); console.log("loaded"); } catch { console.log("blocked"); }', 'Success', 'blocked');
            const pageTest = await runner.run('Html', [{ name: 'index.html', content: '<p>safe</p><script>document.body.innerHTML = "ran"</script><img src="x" onerror="document.body.innerHTML = \'ran\'"><meta http-equiv="refresh" content="0;url=http://127.0.0.1:1">' }], ['text p']);
            if (!passes(pageTest, [{ expected: 'safe' }])) { fail(`a page's own scripts don't run\n      ${describe(pageTest)}`); }

            // A pasted page must not get out, also not by writing markup that is read differently the second time.
            const hit = `${runner.base}/hit`;
            const escapes = [
                [{ name: 'index.html', content: `<p>x</p><noscript><style></noscript><meta http-equiv=refresh content='0;url=${hit}'><textarea></style></noscript>` }],
                [{ name: 'index.html', content: '<link rel="stylesheet" href="style.css"><p>x</p>' },
                    { name: 'style.css', content: `</style><meta http-equiv=refresh content='0;url=${hit}'><textarea>` }],
            ];
            for (const files of escapes) { await runner.run('Html', files, ['text p'], { timeoutMs: 1000 }); }
            await new Promise((resolve) => setTimeout(resolve, 500));
            if (runner.hits()) { fail('a pasted page reached the network'); }

            await expect('a flood of messages is stopped', 'JavaScript', 'const s = "a".repeat(65536); for (;;) self.postMessage({ type: "output", text: s });', 'OutputLimit', undefined, { timeoutMs: 3000 });
            const huge = await one('JavaScript', 'self.postMessage({ type: "failed", message: "A".repeat(5e6) });');
            if ((huge.runs[0]?.stderr.length ?? 0) > 20000) { fail('a forged message gets past the output limit'); }
            await expect('the runner still works afterwards', 'JavaScript', 'console.log("ok")', 'Success', 'ok');
        }
        console.log(failures ? `${failures} failure(s)` : `${chosen.length} tasks and the sandbox checks pass`);
    } finally {
        await runner.close();
        process.exitCode = failures ? 1 : 0;
    }
}

main().catch((error) => { console.error(error); process.exit(1); });
