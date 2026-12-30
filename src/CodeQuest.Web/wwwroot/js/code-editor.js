// The code editor: Monaco when it's available (served from /lib/monaco), otherwise a plain textarea,
// so the playground always works. Touch screens get the textarea too: Monaco doesn't support mobile browsers,
// and there it swallows swipes, so the page can't be scrolled past it. Blazor talks to it through the functions exported below.

const MONACO_BASE = '/lib/monaco/vs';
let monacoPromise;

function loadMonaco() {
    if (monacoPromise) { return monacoPromise; }
    monacoPromise = new Promise((resolve) => {
        if (window.monaco?.editor) { resolve(window.monaco); return; }
        const script = document.createElement('script');
        script.src = `${MONACO_BASE}/loader.js`;
        script.onload = () => {
            window.require.config({ paths: { vs: MONACO_BASE } });
            window.require(['vs/editor/editor.main'], () => {
                defineThemes(window.monaco);
                resolve(window.monaco);
            }, () => resolve(null));
        };
        script.onerror = () => resolve(null);
        document.head.appendChild(script);
    });
    return monacoPromise;
}

const palettes = {
    light: { base: 'vs', bg: '#f6eedd', line: '#eee3cb', number: '#857a86', active: '#2b2140', cursor: '#b83a2e', select: '#f2a93b66', comment: '6b6076', keyword: 'a8321f', string: '1b655c', num: '8a4b00', type: '3348a0' },
    dark: { base: 'vs-dark', bg: '#120d1b', line: '#1d1629', number: '#80759a', active: '#f5eedf', cursor: '#f2a93b', select: '#f2a93b33', comment: '978da8', keyword: 'ff9f90', string: '7ccabf', num: 'f2c06b', type: 'a9b8ff' },
};

function defineThemes(monaco) {
    for (const [name, p] of Object.entries(palettes)) {
        monaco.editor.defineTheme(`codequest-${name}`, {
            base: p.base,
            inherit: true,
            rules: [
                { token: 'comment', foreground: p.comment, fontStyle: 'italic' },
                { token: 'keyword', foreground: p.keyword },
                { token: 'string', foreground: p.string },
                { token: 'number', foreground: p.num },
                { token: 'type', foreground: p.type },
            ],
            colors: {
                'editor.background': p.bg,
                'editor.lineHighlightBackground': p.line,
                'editorLineNumber.foreground': p.number,
                'editorLineNumber.activeForeground': p.active,
                'editorCursor.foreground': p.cursor,
                'editor.selectionBackground': p.select,
                'editorIndentGuide.background1': p.line,
                'editorWidget.background': p.line,
            },
        });
    }
    window.addEventListener('codequest:theme', () => monaco.editor.setTheme(themeName()));
}

const themeName = () => (window.codequestTheme?.isDark() ? 'codequest-dark' : 'codequest-light');

/** Follows the keys pressed in an editor. True for a Tab that comes right after Escape: that one moves the focus. */
function tabLeavesAfterEscape() {
    let escaped = false;
    return (e) => {
        if (e.key === 'Shift') { return false; }
        const leaves = escaped && e.key === 'Tab';
        escaped = e.key === 'Escape';
        return leaves;
    };
}

const draftKey = (key) => `codequest:draft:${key}`;

function readDraft(key) {
    try { return key ? localStorage.getItem(draftKey(key)) : null; } catch { return null; }
}

function writeDraft(key, value) {
    try { if (key) { localStorage.setItem(draftKey(key), value); } } catch { /* storage may be blocked */ }
}

function clearDraft(key) {
    try { if (key) { localStorage.removeItem(draftKey(key)); } } catch { /* ignore */ }
}

/**
 * Creates an editor inside `host`.
 * options: { language: 'python' | 'csharp', value, draftKey, readOnly }
 * dotnet: a DotNetObjectReference with a JSInvokable "RunFromEditor" method (Ctrl/Cmd+Enter).
 */
export async function create(host, options, dotnet) {
    const initial = readDraft(options.draftKey) ?? options.value ?? '';
    const touch = matchMedia('(hover: none) and (pointer: coarse)').matches;
    const monaco = touch ? null : await loadMonaco();
    // Saves shortly after typing stops, and straight away when the page or the editor goes away.
    let saveTimer;
    let pending;
    const flush = () => {
        clearTimeout(saveTimer);
        if (pending) { writeDraft(options.draftKey, pending()); pending = null; }
    };
    const scheduleSave = (getValue) => {
        clearTimeout(saveTimer);
        pending = getValue;
        saveTimer = setTimeout(flush, 400);
    };
    const cancelSave = () => { clearTimeout(saveTimer); pending = null; };
    window.addEventListener('pagehide', flush);
    const stopSaving = () => { flush(); window.removeEventListener('pagehide', flush); };

    if (monaco) {
        host.classList.add('editor-monaco');
        const editor = monaco.editor.create(host, {
            value: initial,
            language: options.language,
            theme: themeName(),
            automaticLayout: true,
            minimap: { enabled: false },
            fontFamily: '"IBM Plex Mono", "Cascadia Code", ui-monospace, Consolas, monospace',
            fontLigatures: false,
            fontSize: 14,
            lineHeight: 22,
            tabSize: 4,
            insertSpaces: true,
            scrollBeyondLastLine: false,
            renderLineHighlight: 'all',
            padding: { top: 12, bottom: 12 },
            readOnly: !!options.readOnly,
            ariaLabel: options.label,
        });
        editor.addCommand(monaco.KeyMod.CtrlCmd | monaco.KeyCode.Enter, () => dotnet?.invokeMethodAsync('RunFromEditor'));
        // Tab indents, so a keyboard user needs a way out: Escape makes the next Tab leave the editor.
        const leave = tabLeavesAfterEscape();
        editor.onKeyDown((e) => { if (leave(e.browserEvent)) { e.stopPropagation(); } });
        editor.onDidChangeModelContent(() => scheduleSave(() => editor.getValue()));
        return {
            kind: 'monaco',
            getValue: () => editor.getValue(),
            setValue: (value) => { editor.setValue(value ?? ''); cancelSave(); },
            setLanguage: (language) => monaco.editor.setModelLanguage(editor.getModel(), language),
            setMarkers: (markers) => monaco.editor.setModelMarkers(editor.getModel(), 'codequest', (markers ?? []).map((m) => ({
                severity: m.severity === 'Warning' ? monaco.MarkerSeverity.Warning : monaco.MarkerSeverity.Error,
                message: m.message,
                startLineNumber: m.line,
                startColumn: m.column,
                endLineNumber: m.line,
                endColumn: editor.getModel().getLineMaxColumn(Math.min(m.line, editor.getModel().getLineCount())),
            }))),
            reveal: (line, column) => { editor.revealLineInCenter(line); editor.setPosition({ lineNumber: line, column }); editor.focus(); },
            dispose: () => { stopSaving(); editor.dispose(); },
        };
    }

    // Fallback: a plain textarea that still handles Tab and Ctrl/Cmd+Enter.
    host.classList.add('editor-plain');
    const area = document.createElement('textarea');
    area.className = 'editor-textarea';
    area.spellcheck = false;
    area.autocapitalize = 'off';
    area.autocomplete = 'off';
    area.setAttribute('autocorrect', 'off');
    area.wrap = 'off';
    area.value = initial;
    area.readOnly = !!options.readOnly;
    area.setAttribute('aria-label', options.label);
    const leave = tabLeavesAfterEscape();
    area.addEventListener('keydown', (e) => {
        if (leave(e)) { return; }
        if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) { e.preventDefault(); dotnet?.invokeMethodAsync('RunFromEditor'); }
        if (e.key === 'Tab' && !e.shiftKey) {
            e.preventDefault();
            const { selectionStart: s, selectionEnd: end } = area;
            area.setRangeText('    ', s, end, 'end');
            scheduleSave(() => area.value);
        }
    });
    // Phones have no Tab key: a new line starts at the indentation of the line above, one step in after : or {
    area.addEventListener('beforeinput', (e) => {
        if (e.inputType !== 'insertLineBreak' || e.isComposing) { return; }
        const line = area.value.slice(0, area.selectionStart).split('\n').at(-1);
        const indent = line.match(/^[ \t]*/)[0] + (/[:{]\s*$/.test(line) ? '    ' : '');
        if (!indent) { return; }
        e.preventDefault();
        document.execCommand('insertText', false, `\n${indent}`); // unlike setRangeText, this keeps undo working
    });
    area.addEventListener('input', () => scheduleSave(() => area.value));
    host.appendChild(area);
    return {
        kind: 'plain',
        getValue: () => area.value,
        setValue: (value) => { area.value = value ?? ''; cancelSave(); },
        setLanguage: () => { },
        setMarkers: () => { },
        reveal: (line) => {
            const lines = area.value.split('\n');
            const offset = lines.slice(0, line - 1).reduce((sum, l) => sum + l.length + 1, 0);
            area.focus();
            area.setSelectionRange(offset, offset + (lines[line - 1]?.length ?? 0));
        },
        dispose: () => { stopSaving(); area.remove(); },
    };
}

export function getValue(editor) { return editor.getValue(); }
export function setValue(editor, value, key) { editor.setValue(value); clearDraft(key); }
export function setLanguage(editor, language) { editor.setLanguage(language); }
export function setMarkers(editor, markers) { editor.setMarkers(markers); }
export function reveal(editor, line, column) { editor.reveal(line, column); }
export function kind(editor) { return editor.kind; }
export function dispose(editor) { editor?.dispose(); }
