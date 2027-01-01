// Turns the learner's files into CommonJS with the real TypeScript compiler, in a worker of its own that
// never runs learner code. TypeScript files are type-checked; JavaScript and JSX only have to parse.
// Loaded after typescript.js, which defines `ts`.
'use strict';

const GLOBALS = `
declare const console: { log(...data: unknown[]): void; info(...data: unknown[]): void; warn(...data: unknown[]): void; error(...data: unknown[]): void; table(data: unknown): void; };
/** The next line of the input, or undefined when there are no more. */
declare function readLine(): string | undefined;
declare function setTimeout(callback: (...args: any[]) => void, ms?: number, ...args: any[]): number;
declare function clearTimeout(id: number): void;
declare function setInterval(callback: (...args: any[]) => void, ms?: number, ...args: any[]): number;
declare function clearInterval(id: number): void;
`;

const parsed = new Map(); // lib file name -> SourceFile, kept between jobs

function compile(language, files, libs) {
    const typed = language === 'TypeScript';
    const options = {
        target: ts.ScriptTarget.ES2022,
        module: ts.ModuleKind.CommonJS,
        moduleResolution: ts.ModuleResolutionKind.Bundler,
        jsx: ts.JsxEmit.ReactJSX,
        allowJs: true,
        checkJs: false,
        strict: true,
        esModuleInterop: true,
        ignoreDeprecations: '6.0',
        sourceMap: true,
        inlineSources: false,
        noEmitOnError: false,
        types: [],
        lib: ['lib.es2022.d.ts'],
        outDir: '/out',
        rootDir: '/src',
    };
    const sources = new Map(files.filter((f) => /\.(tsx?|jsx?)$/i.test(f.name)).map((f) => [`/src/${f.name}`, f.content]));
    if (typed) sources.set('/src/codequest.globals.d.ts', GLOBALS);
    const emitted = new Map();
    const read = (name) => sources.get(name) ?? libs[name.slice(name.lastIndexOf('/') + 1)];
    const host = {
        getSourceFile(name, target) {
            const text = read(name);
            if (text === undefined) return undefined;
            if (sources.has(name)) return ts.createSourceFile(name, text, target, true);
            if (!parsed.has(name)) parsed.set(name, ts.createSourceFile(name, text, target, true));
            return parsed.get(name);
        },
        getDefaultLibFileName: () => '/lib/lib.es2022.d.ts',
        getDefaultLibLocation: () => '/lib',
        writeFile: (name, text) => emitted.set(name, text),
        getCurrentDirectory: () => '/',
        getCanonicalFileName: (name) => name,
        useCaseSensitiveFileNames: () => true,
        getNewLine: () => '\n',
        fileExists: (name) => read(name) !== undefined,
        readFile: read,
        directoryExists: () => true,
        getDirectories: () => [],
    };
    // JavaScript needs no declarations, which keeps it quick.
    const program = ts.createProgram([...sources.keys()], typed ? options : { ...options, noLib: true }, host);
    const problems = [...program.getSyntacticDiagnostics()];
    if (typed && problems.length === 0) {
        problems.push(...program.getGlobalDiagnostics(), ...program.getSemanticDiagnostics());
    }

    const diagnostics = problems.filter((d) => d.category === ts.DiagnosticCategory.Error).slice(0, 20).map((d) => {
        const at = d.file ? d.file.getLineAndCharacterOfPosition(d.start ?? 0) : { line: 0, character: 0 };
        const name = d.file ? d.file.fileName.replace('/src/', '') : null;
        return {
            severity: 'Error', message: ts.flattenDiagnosticMessageText(d.messageText, '\n'),
            line: at.line + 1, column: at.character + 1, code: `TS${d.code}`, file: name,
        };
    });
    if (diagnostics.length) return { success: false, diagnostics, modules: [] };

    program.emit();
    const modules = [...sources.keys()].filter((name) => !name.endsWith('.d.ts')).map((name) => {
        const base = name.slice('/src/'.length);
        const stem = base.replace(/\.[^.]+$/, '');
        const code = emitted.get(`/out/${stem}.js`) ?? emitted.get(`/out/${stem}.jsx`) ?? '';
        const map = emitted.get(`/out/${stem}.js.map`);
        return { name: base, code: code.replace(/\n?\/\/# sourceMappingURL=.*$/, ''), mappings: map ? JSON.parse(map).mappings : '' };
    });
    return { success: true, diagnostics: [], modules };
}

let libs = {};
self.onmessage = ({ data }) => {
    if (data.type === 'libs') { libs = JSON.parse(data.libs); return; }
    if (data.type !== 'compile') return;
    try {
        self.postMessage({ type: 'compiled', id: data.id, ...compile(data.language, data.files, libs) });
    } catch (error) {
        self.postMessage({ type: 'failed', id: data.id, message: String(error && error.message || error) });
    }
};
self.postMessage({ type: 'ready', description: `TypeScript ${ts.version}` });
