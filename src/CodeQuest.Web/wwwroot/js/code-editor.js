// The code editor: Monaco when it's available (served from /lib/monaco), otherwise a plain textarea,
// so the playground always works. Blazor talks to it through the functions exported below.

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
                defineTheme(window.monaco);
                resolve(window.monaco);
            }, () => resolve(null));
        };
        script.onerror = () => resolve(null);
        document.head.appendChild(script);
    });
    return monacoPromise;
}

function defineTheme(monaco) {
    monaco.editor.defineTheme('codequest', {
        base: 'vs-dark',
        inherit: true,
        rules: [
            { token: 'comment', foreground: '6b7299', fontStyle: 'italic' },
            { token: 'keyword', foreground: 'c4a1ff' },
            { token: 'string', foreground: '7ee2b8' },
            { token: 'number', foreground: 'fbbf24' },
            { token: 'type', foreground: '67e8f9' },
        ],
        colors: {
            'editor.background': '#070912',
            'editor.lineHighlightBackground': '#151935',
            'editorLineNumber.foreground': '#3f4573',
            'editorLineNumber.activeForeground': '#9aa1c9',
            'editorCursor.foreground': '#22d3ee',
            'editor.selectionBackground': '#8b5cf655',
            'editorIndentGuide.background1': '#1c2145',
            'editorWidget.background': '#11142a',
        },
    });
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
    const monaco = await loadMonaco();
    let saveTimer;
    const scheduleSave = (getValue) => {
        clearTimeout(saveTimer);
        saveTimer = setTimeout(() => writeDraft(options.draftKey, getValue()), 400);
    };

    if (monaco) {
        host.classList.add('editor-monaco');
        const editor = monaco.editor.create(host, {
            value: initial,
            language: options.language,
            theme: 'codequest',
            automaticLayout: true,
            minimap: { enabled: false },
            fontFamily: '"JetBrains Mono", "Cascadia Code", "Fira Code", ui-monospace, Consolas, monospace',
            fontLigatures: false,
            fontSize: 14,
            lineHeight: 22,
            tabSize: 4,
            insertSpaces: true,
            scrollBeyondLastLine: false,
            renderLineHighlight: 'all',
            padding: { top: 12, bottom: 12 },
            readOnly: !!options.readOnly,
            ariaLabel: 'Code editor. Press Control+Enter to run.',
        });
        editor.addCommand(monaco.KeyMod.CtrlCmd | monaco.KeyCode.Enter, () => dotnet?.invokeMethodAsync('RunFromEditor'));
        editor.onDidChangeModelContent(() => scheduleSave(() => editor.getValue()));
        return {
            kind: 'monaco',
            getValue: () => editor.getValue(),
            setValue: (value) => editor.setValue(value ?? ''),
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
            dispose: () => { clearTimeout(saveTimer); editor.dispose(); },
        };
    }

    // Fallback: a plain textarea that still handles Tab and Ctrl/Cmd+Enter.
    host.classList.add('editor-plain');
    const area = document.createElement('textarea');
    area.className = 'editor-textarea';
    area.spellcheck = false;
    area.value = initial;
    area.readOnly = !!options.readOnly;
    area.setAttribute('aria-label', 'Code editor. Press Control+Enter to run.');
    area.addEventListener('keydown', (e) => {
        if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) { e.preventDefault(); dotnet?.invokeMethodAsync('RunFromEditor'); }
        if (e.key === 'Tab' && !e.shiftKey) {
            e.preventDefault();
            const { selectionStart: s, selectionEnd: end } = area;
            area.setRangeText('    ', s, end, 'end');
            scheduleSave(() => area.value);
        }
    });
    area.addEventListener('input', () => scheduleSave(() => area.value));
    host.appendChild(area);
    return {
        kind: 'plain',
        getValue: () => area.value,
        setValue: (value) => { area.value = value ?? ''; },
        setLanguage: () => { },
        setMarkers: () => { },
        reveal: (line) => {
            const lines = area.value.split('\n');
            const offset = lines.slice(0, line - 1).reduce((sum, l) => sum + l.length + 1, 0);
            area.focus();
            area.setSelectionRange(offset, offset + (lines[line - 1]?.length ?? 0));
        },
        dispose: () => { clearTimeout(saveTimer); area.remove(); },
    };
}

export function getValue(editor) { return editor.getValue(); }
export function setValue(editor, value, key) { editor.setValue(value); clearDraft(key); }
export function setLanguage(editor, language) { editor.setLanguage(language); }
export function setMarkers(editor, markers) { editor.setMarkers(markers); }
export function reveal(editor, line, column) { editor.reveal(line, column); }
export function kind(editor) { return editor.kind; }
export function dispose(editor) { editor?.dispose(); }
