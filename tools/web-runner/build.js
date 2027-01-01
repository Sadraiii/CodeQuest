// Builds the generated files of the JavaScript, TypeScript and React runner. The output is committed, so
// neither the app nor its tests need npm. Run `npm ci && npm run build` here after changing a version.
const esbuild = require('esbuild');
const fs = require('node:fs');
const path = require('node:path');

const out = path.resolve(__dirname, '../../src/CodeQuest.Web/wwwroot/runner/web');
const licenses = path.resolve(__dirname, '../../src/CodeQuest.Web/wwwroot/licenses');
const modules = path.resolve(__dirname, 'node_modules');
const typescript = path.join(modules, 'typescript/lib');

async function build() {
    await esbuild.build({
        entryPoints: [path.join(typescript, 'typescript.js')],
        outfile: path.join(out, 'typescript.js'),
        minify: true, legalComments: 'none', logLevel: 'warning',
    });

    // The declarations the type checker needs: es2022 and everything it refers to. No DOM, no Node.
    const libs = {};
    const add = (name) => {
        const file = `lib.${name}.d.ts`;
        if (libs[file]) return;
        libs[file] = fs.readFileSync(path.join(typescript, file), 'utf8').replace(/^\/\*![\s\S]*?\*\/\s*/, '');
        for (const reference of libs[file].matchAll(/\/\/\/ <reference lib="([^"]+)" \/>/g)) add(reference[1]);
    };
    add('es2022');
    fs.writeFileSync(path.join(out, 'typescript-libs.json'), JSON.stringify(libs));

    await esbuild.build({
        entryPoints: [path.join(__dirname, 'react-entry.js')],
        outfile: path.join(out, 'react.js'),
        bundle: true, minify: true, format: 'iife', legalComments: 'none', logLevel: 'warning',
        define: { 'process.env.NODE_ENV': '"production"' },
    });

    const notices = ['typescript', 'react', 'react-dom', 'scheduler', 'linkedom'].map((name) => {
        const folder = path.join(modules, name);
        const license = fs.readdirSync(folder).find((f) => /^licen[cs]e/i.test(f));
        const { version } = require(path.join(folder, 'package.json'));
        return `${name} ${version}\n\n${license ? fs.readFileSync(path.join(folder, license), 'utf8') : ''}`;
    });
    fs.writeFileSync(path.join(licenses, 'web-runner.txt'), notices.join('\n\n----\n\n'));
}

build().catch((error) => { console.error(error); process.exit(1); });
