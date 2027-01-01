// Reads the Python code tasks straight from the C# catalogs, so the tests need no .NET SDK.
// It understands just what those files use: string literals (raw, regular, verbatim), calls,
// collection expressions, named arguments and simple names. Anything else throws.
const fs = require('fs');
const path = require('path');

function parser(source) {
    let i = 0;
    const fail = (what) => { throw new Error(`${what} at line ${source.slice(0, i).split('\n').length}`); };
    const skip = () => {
        for (;;) {
            const m = /^(\s+|\/\/[^\n]*|\/\*[\s\S]*?\*\/)/.exec(source.slice(i));
            if (!m) return;
            i += m[0].length;
        }
    };
    const eat = (token) => { skip(); if (!source.startsWith(token, i)) return false; i += token.length; return true; };
    const ESCAPES = { n: '\n', t: '\t', r: '\r', '"': '"', '\\': '\\', 0: '\0' };

    function string() {
        const raw = /^"{3,}/.exec(source.slice(i));
        if (raw) {
            const quote = raw[0];
            const end = source.indexOf(quote, i + quote.length);
            if (end < 0) fail('Unterminated raw string');
            let body = source.slice(i + quote.length, end);
            i = end + quote.length;
            if (!body.includes('\n')) return body;
            const lines = body.replace(/\r\n/g, '\n').split('\n');
            const indent = lines.pop();
            lines.shift();
            return lines.map((l) => (l.startsWith(indent) ? l.slice(indent.length) : l.trim() === '' ? '' : fail('Bad raw string indent'))).join('\n');
        }
        const verbatim = source[i] === '@';
        i += verbatim ? 2 : 1;
        let out = '';
        while (source[i] !== '"' || (verbatim && source[i + 1] === '"')) {
            if (i >= source.length) fail('Unterminated string');
            if (verbatim && source[i] === '"') { out += '"'; i += 2; }
            else if (!verbatim && source[i] === '\\') {
                const e = ESCAPES[source[i + 1]];
                if (e === undefined) fail('Unknown escape');
                out += e; i += 2;
            } else out += source[i++];
        }
        i++;
        return out;
    }

    function list(close) {
        const items = [];
        while (!eat(close)) {
            const named = /^\s*([A-Za-z_]\w*)\s*:/.exec(source.slice(i));
            if (named) { i += named[0].length; items.push({ name: named[1], value: expression() }); }
            else items.push(expression());
            if (!eat(',')) { if (!eat(close)) fail(`Expected ${close}`); break; }
        }
        return items;
    }

    function expression() {
        skip();
        if (source[i] === '"' || source.startsWith('@"', i)) {
            const text = string();
            eat('.ReplaceLineEndings("\\n")');
            return text;
        }
        if (eat('[')) return list(']');
        const word = /^[A-Za-z_][\w.]*|^-?\d[\d_]*/.exec(source.slice(i));
        if (!word) fail('Unexpected token');
        i += word[0].length;
        // `new(...)` and `new Name(...)` read the same.
        if (eat('(')) return { call: word[0], args: list(')'), ...initializer() };
        return word[0];
    }

    // An object initializer, `{ Name = value, ... }`, as a task of several files has.
    function initializer() {
        if (!eat('{')) return {};
        const set = {};
        while (!eat('}')) {
            const name = /^[A-Za-z_]\w*/.exec((skip(), source.slice(i)));
            if (!name) fail('Expected a property name');
            i += name[0].length;
            if (!eat('=')) fail('Expected =');
            set[name[0]] = expression();
            if (!eat(',')) { if (!eat('}')) fail('Expected }'); break; }
        }
        return { set };
    }

    return {
        at(index) { i = index; return expression(); },
        // A call, and what a `with { ... }` after it sets.
        withAt(index) {
            i = index;
            const value = expression();
            return eat('with') ? { ...value, set: { ...value.set, ...initializer().set } } : value;
        },
    };
}

const tests = (items) => items.map((t) => ({ input: t.args[0], expected: t.args[1] }));

module.exports = function pythonTasks(repo) {
    const content = path.join(repo, 'src/CodeQuest.Infrastructure/Content');
    const tasks = [];
    const read = (file, pattern, map) => {
        const source = fs.readFileSync(path.join(content, file), 'utf8').replace(/\r\n/g, '\n');
        const p = parser(source);
        for (const match of source.matchAll(pattern)) tasks.push(map(p.at(match.index).args));
    };
    read('Exercises/LessonExerciseCatalog.Python.cs', /\bTask\(\s*"python"/g,
        (a) => ({ slug: `${a[0]}.${a[1]}`, starter: a[5], solution: a[6], tests: tests(a[8]) }));
    for (const part of ['Foundations', 'Web', 'Web2', 'Pro', 'Deep']) {
        read(`Exercises/LessonExerciseCatalog.Security${part}.cs`, /\bTask\(\s*"cybersecurity"/g,
            (a) => ({ slug: `${a[0]}.${a[1]}`, starter: a[5], solution: a[6], tests: tests(a[8]) }));
    }
    for (const part of [1, 2, 3, 4, 'Deep']) {
        read(`Exercises/LessonExerciseCatalog.MachineLearning${part}.cs`, /\bTask\(\s*"machine-learning"/g,
            (a) => ({ slug: `${a[0]}.${a[1]}`, starter: a[5], solution: a[6], tests: tests(a[8]) }));
    }
    for (const part of [1, 2, 3]) {
        read(`Exercises/LessonExerciseCatalog.Algorithms${part}.cs`, /\bTask\(\s*"algorithms"/g,
            (a) => ({ slug: `${a[0]}.${a[1]}`, starter: a[5], solution: a[6], tests: tests(a[8]) }));
    }
    for (const part of [1, 2]) {
        read(`Exercises/LessonExerciseCatalog.Architecture${part}.cs`, /\bTask\(\s*"architecture"/g,
            (a) => ({ slug: `${a[0]}.${a[1]}`, starter: a[5], solution: a[6], tests: tests(a[8]) }));
    }
    for (const part of [1, 2, 3]) {
        read(`Exercises/LessonExerciseCatalog.Networking${part}.cs`, /\bTask\(\s*"networking"/g,
            (a) => ({ slug: `${a[0]}.${a[1]}`, starter: a[5], solution: a[6], tests: tests(a[8]) }));
    }
    // A SQL task is the learner's query.sql beside the hidden main.py that runs it.
    const runnerFile = fs.readFileSync(path.join(content, 'Exercises/LessonExerciseCatalog.SqlRunner.cs'), 'utf8').replace(/\r\n/g, '\n');
    const runner = parser(runnerFile).at(runnerFile.indexOf('"""', runnerFile.indexOf('SqlRunner =')));
    const sql = (code) => [{ name: 'query.sql', content: code }, { name: 'main.py', content: runner }];
    for (const part of [1, 2]) {
        read(`Exercises/LessonExerciseCatalog.Sql${part}.cs`, /\bSqlTask\(\s*"/g,
            (a) => ({ slug: `sql.${a[0]}`, starter: sql(a[4]), solution: sql(a[5]), tests: tests(a[7]) }));
    }
    for (const file of ['ChallengeCatalog.cs', 'ChallengeCatalog.BugHunts.cs']) {
    const source = fs.readFileSync(path.join(content, 'Challenges', file), 'utf8').replace(/\r\n/g, '\n');
        const forge = parser(source);
        for (const match of source.matchAll(/\bnew\(\s*"[\w-]+",\s*"(?:[^"\\]|\\.)*",\s*CodeLanguage\.Python/g)) {
            const { args: a, set } = forge.at(match.index);
            const task = { slug: a[0], starter: a[7], solution: a[8], tests: tests(a[10]) };
            if (set?.Files) {
                // Every file, as Challenge.Program puts them together.
                const main = set.FileName ?? 'main.py';
                const program = (code, finished) => [{ name: main, content: code },
                    ...set.Files.map((f) => ({ name: f.args[0], content: (finished && f.set?.Solution) || (f.args[1] === 'LessonExerciseCatalog.SqlRunner' ? runner : f.args[1]) }))];
                task.starter = program(task.starter, false);
                task.solution = program(task.solution, true);
            }
            tasks.push(task);
        }
    }
    // Projects: each step starts from the solution of the step before.
    {
        const source = fs.readFileSync(path.join(content, 'Challenges', 'ProjectCatalog.cs'), 'utf8').replace(/\r\n/g, '\n');
        const projects = parser(source);
        for (const match of source.matchAll(/\bProject\(\s*"[\w-]+",\s*"[\w-]+",\s*CodeLanguage\.Python/g)) {
            const { args: a } = projects.at(match.index);
            const as = a[1] === 'sql' ? sql : (code) => code;
            a[6].forEach(({ args: step }, i) => tasks.push({ slug: `project.${a[0]}.${i + 1}`,
                starter: as(i === 0 ? a[5] : a[6][i - 1].args[2]), solution: as(step[2]), tests: tests(step[4]) }));
        }
    }
    return tasks;
};

module.exports.parser = parser;
