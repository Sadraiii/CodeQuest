// The code editor on touch screens: CodeMirror 6, which Monaco isn't made for. code-editor.js loads the bundle.
// Change this file and run `npm ci && npm run build` here; never edit the built file.
import { EditorState, StateEffect, StateField, RangeSetBuilder, Compartment } from '@codemirror/state';
import { EditorView, keymap, lineNumbers, highlightActiveLine, gutterLineClass, GutterMarker } from '@codemirror/view';
import { history, historyKeymap, defaultKeymap } from '@codemirror/commands';
import { syntaxHighlighting, HighlightStyle, bracketMatching, StreamLanguage, indentUnit } from '@codemirror/language';
import { python } from '@codemirror/lang-python';
import { javascript } from '@codemirror/lang-javascript';
import { html } from '@codemirror/lang-html';
import { css } from '@codemirror/lang-css';
import { csharp } from '@codemirror/legacy-modes/mode/clike';
import { tags as t } from '@lezer/highlight';

// The bench is ink in both themes, so one palette does, the same as Monaco's in code-editor.js.
const colours = HighlightStyle.define([
    { tag: t.comment, color: '#a49bb8', fontStyle: 'italic' },
    { tag: [t.keyword, t.operatorKeyword, t.modifier], color: '#ff9f90' },
    { tag: [t.string, t.special(t.string)], color: '#7ccabf' },
    { tag: [t.number, t.bool], color: '#f2c06b' },
    { tag: [t.typeName, t.className], color: '#a9b8ff' },
]);

// 16px at the least, or iPhones zoom in on the field.
const theme = EditorView.theme({
    '&': { height: '100%', width: '100%', background: 'transparent', color: '#f5eedf', fontSize: '1rem' },
    '&.cm-focused': { outline: 'none' },
    '.cm-scroller': { fontFamily: 'var(--font-mono)', lineHeight: '1.6' },
    '.cm-content': { caretColor: '#f2a93b', padding: '0.9rem 0' },
    '.cm-cursor': { borderLeftColor: '#f2a93b' },
    '.cm-gutters': { border: 'none', color: '#8d82a6' },
    '.cm-lineNumbers .cm-gutterElement': { minWidth: '2.6rem', padding: '0 0.5rem 0 0.6rem' },
    '.cm-lineNumbers .cm-gutterElement.marked': { color: '#fffdf7', background: 'var(--red)', borderRadius: '3px 8px 8px 3px' },
    '.cm-activeLine': { background: '#352a4d66' },
}, { dark: true });

// Line numbers marked after a run; any edit clears them.
const mark = StateEffect.define();
const marker = new (class extends GutterMarker { elementClass = 'marked'; })();
const marks = StateField.define({
    create: () => [],
    update: (lines, tr) => tr.effects.find((e) => e.is(mark))?.value ?? (tr.docChanged ? [] : lines),
    provide: (field) => gutterLineClass.compute([field], (state) => {
        const builder = new RangeSetBuilder();
        for (const line of [...new Set(state.field(field))].sort((a, b) => a - b)) {
            if (line >= 1 && line <= state.doc.lines) { const { from } = state.doc.line(line); builder.add(from, from, marker); }
        }
        return builder.finish();
    }),
});

// A new line starts at the indentation of the line above, one step in after : or {
function newLine(view) {
    const { from } = view.state.selection.main;
    const before = view.state.doc.lineAt(from).text.slice(0, from - view.state.doc.lineAt(from).from);
    const indent = before.match(/^[ \t]*/)[0] + (/[:{]\s*$/.test(before) ? '    ' : '');
    view.dispatch(view.state.replaceSelection(`\n${indent}`), { scrollIntoView: true, userEvent: 'input' });
    return true;
}

const grammars = {
    csharp: () => StreamLanguage.define(csharp),
    javascript: () => javascript({ jsx: true }),
    typescript: () => javascript({ typescript: true }),
    html: () => html(),
    css: () => css(),
};
const grammar = (language) => (grammars[language] ?? python)();

/**
 * options: { doc, language, label, readOnly, plainText(text), run(), leaves(keyEvent), changed() }
 * Returns what code-editor.js needs to drive the editor and its row of code keys.
 */
export function create(parent, options) {
    const language = new Compartment();
    let silent = false;
    const extensions = [
        lineNumbers(), marks, history(), highlightActiveLine(), bracketMatching(),
        indentUnit.of('    '), EditorState.tabSize.of(4),
        EditorView.domEventHandlers({
            // Tab indents; Escape makes the next Tab leave the editor, so it isn't handled here.
            keydown: (e, view) => {
                if (options.leaves(e)) { return true; }
                if (e.key === 'Tab' && !e.shiftKey) { e.preventDefault(); insert(view, '    '); return true; }
                return false;
            },
        }),
        keymap.of([
            { key: 'Mod-Enter', run: () => { options.run(); return true; } },
            { key: 'Enter', run: newLine },
            ...defaultKeymap, ...historyKeymap,
        ]),
        EditorView.inputHandler.of((view, from, to, text) => {
            const plain = options.plainText(text);
            if (plain === text) { return false; }
            view.dispatch({ changes: { from, to, insert: plain }, selection: { anchor: from + plain.length }, userEvent: 'input.type' });
            return true;
        }),
        language.of(grammar(options.language)),
        syntaxHighlighting(colours), theme,
        EditorState.readOnly.of(!!options.readOnly),
        EditorView.contentAttributes.of({ 'aria-label': options.label, autocorrect: 'off', autocapitalize: 'off', autocomplete: 'off', spellcheck: 'false' }),
        EditorView.updateListener.of((update) => { if (update.docChanged && !silent) { options.changed(); } }),
    ];
    const view = new EditorView({ parent, state: EditorState.create({ doc: options.doc, extensions }) });
    const insert = (target, text) => target.dispatch(target.state.replaceSelection(text), { scrollIntoView: true, userEvent: 'input.type' });

    return {
        content: view.contentDOM,
        getValue: () => view.state.doc.toString(),
        setValue: (value) => {
            silent = true;
            view.dispatch({ changes: { from: 0, to: view.state.doc.length, insert: value }, effects: mark.of([]) });
            silent = false;
        },
        setLanguage: (name) => view.dispatch({ effects: language.reconfigure(grammar(name)) }),
        setMarkers: (lines) => view.dispatch({ effects: mark.of(lines) }),
        reveal: (number) => {
            const line = view.state.doc.line(Math.min(Math.max(number, 1), view.state.doc.lines));
            view.focus();
            view.dispatch({ selection: { anchor: line.from, head: line.to }, scrollIntoView: true });
        },
        insert: (text) => insert(view, text),
        selected: () => view.state.sliceDoc(view.state.selection.main.from, view.state.selection.main.to),
        moveBack: (by) => view.dispatch({ selection: { anchor: view.state.selection.main.to - by } }),
        focus: () => view.contentDOM.focus({ preventScroll: true }),
        blur: () => view.contentDOM.blur(),
        dispose: () => view.destroy(),
    };
}
