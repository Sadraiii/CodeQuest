// The code editor: Monaco on computers (served from /lib/monaco) and CodeMirror on touch screens, since Monaco
// doesn't support mobile browsers and swallows swipes there. A plain textarea stands in when either can't load,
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
                defineThemes(window.monaco);
                resolve(window.monaco);
            }, () => resolve(null));
        };
        script.onerror = () => resolve(null);
        document.head.appendChild(script);
    });
    return monacoPromise;
}

// The bench is ink in both themes, so both palettes are dark.
const ink = { base: 'vs-dark', number: '#8d82a6', active: '#f5eedf', cursor: '#f2a93b', select: '#f2a93b33', comment: 'a49bb8', keyword: 'ff9f90', string: '7ccabf', num: 'f2c06b', type: 'a9b8ff' };
const palettes = {
    light: { ...ink, bg: '#2b2140', line: '#352a4d' },
    dark: { ...ink, bg: '#120d1b', line: '#1d1629' },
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

// Drafts live in the database. This browser keeps a copy with the time it was written, for what is typed
// while the server can't be reached: whichever of the two is newer is the one that opens.
const draftPrefix = 'codequest:draft:';
const draftKey = (key) => `${draftPrefix}${key}`;
const draftTime = (key) => `codequest:draft-at:${key}`;

function readDraft(key) {
    try {
        const content = key ? localStorage.getItem(draftKey(key)) : null;
        return content === null ? null : { content, at: Number(localStorage.getItem(draftTime(key))) || 0 };
    } catch { return null; }
}

function writeDraft(key, value) {
    try {
        if (key) {
            localStorage.setItem(draftKey(key), value);
            localStorage.setItem(draftTime(key), Date.now());
        }
    } catch { /* storage may be blocked */ }
}

function clearDraft(key) {
    try { if (key) { localStorage.removeItem(draftKey(key)); localStorage.removeItem(draftTime(key)); } } catch { /* ignore */ }
}

/** Sends a draft to .NET. A very long one stays in the browser only: it would break the connection, and can't run. */
function sendDraft(dotnet, method, key, value) {
    if (!key || new Blob([value]).size > 30000) { return Promise.resolve(false); }
    return Promise.resolve(dotnet?.invokeMethodAsync(method, key, value)).then(() => true, () => false);
}

/** Moves drafts written before there was a database into it. The browser's copy stays. */
async function importOldDrafts(dotnet) {
    let keys = [];
    try {
        keys = Object.keys(localStorage).filter((k) => k.startsWith(draftPrefix)).map((k) => k.slice(draftPrefix.length))
            .filter((key) => localStorage.getItem(draftTime(key)) === null);
    } catch { return; }
    for (const key of keys) {
        const draft = readDraft(key);
        // Marked as old (time 1) once it is in the database, so it is sent once and never wins over a newer one.
        if (draft && await sendDraft(dotnet, 'ImportDraft', key, draft.content)) {
            try { localStorage.setItem(draftTime(key), 1); } catch { /* sent again next time */ }
        }
    }
}

/**
 * Creates an editor inside `host`.
 * options: { language: 'python' | 'csharp' | 'javascript' | 'typescript' | 'html' | 'css', value, draftKey, stored: { content, at } | null, readOnly }
 * dotnet: a DotNetObjectReference with a JSInvokable "RunFromEditor" method (Ctrl/Cmd+Enter).
 */
export async function create(host, options, dotnet) {
    const local = readDraft(options.draftKey);
    const { stored } = options;
    const newer = local && (!stored || local.at > stored.at);
    const initial = (newer ? local.content : stored?.content) ?? options.value ?? '';
    if (newer && local.content !== stored?.content) { sendDraft(dotnet, 'SaveDraft', options.draftKey, local.content); }
    importOldDrafts(dotnet);
    const touch = matchMedia('(hover: none) and (pointer: coarse)').matches;
    const monaco = touch ? null : await loadMonaco();
    // Saves shortly after typing stops, and straight away when the page or the editor goes away.
    let saveTimer;
    let pending;
    const takePending = () => {
        clearTimeout(saveTimer);
        const value = pending?.() ?? null;
        pending = null;
        if (value !== null) { writeDraft(options.draftKey, value); }
        return value;
    };
    const flush = () => {
        const value = takePending();
        if (value !== null) { sendDraft(dotnet, 'SaveDraft', options.draftKey, value); }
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
            takePending,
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

    const saving = { initial, stopSaving, cancelSave, scheduleSave };
    const withPending = (editor) => ({ ...editor, takePending });
    if (touch) {
        try {
            const { create: createMirror } = await import('../lib/codemirror/codemirror.js');
            return withPending(createTouch(host, options, dotnet, createMirror, saving));
        } catch (error) {
            console.warn('CodeMirror didn\'t load; using a plain text box.', error);
        }
    }

    return withPending(createPlain(host, options, dotnet, saving));
}

// iPhones turn typed quotes and dashes into typographic ones, which no compiler accepts.
const plainText = (text) => text.replace(/[\u201c\u201d\u201e]/g, '"').replace(/[\u2018\u2019]/g, "'").replace(/\u2014/g, '--');

/** CodeMirror, with coloured code and the row of characters a phone keyboard hides. */
function createTouch(host, options, dotnet, createMirror, { initial, stopSaving, cancelSave, scheduleSave }) {
    host.classList.add('editor-touch');
    const leave = tabLeavesAfterEscape();
    let mirror;
    mirror = createMirror(host, {
        doc: initial,
        language: options.language,
        label: options.label,
        readOnly: options.readOnly,
        plainText,
        leaves: leave,
        run: () => dotnet?.invokeMethodAsync('RunFromEditor'),
        changed: () => scheduleSave(() => mirror.getValue()),
    });
    const keys = options.readOnly ? null : codeKeys(mirror, options, dotnet);
    return {
        kind: 'codemirror',
        getValue: () => mirror.getValue(),
        setValue: (value) => { mirror.setValue(value ?? ''); cancelSave(); },
        setLanguage: (language) => { mirror.setLanguage(language); keys?.setLanguage(language); },
        setMarkers: (markers) => mirror.setMarkers(markers.map((m) => m.line)),
        reveal: (line) => mirror.reveal(line),
        dispose: () => { stopSaving(); keys?.dispose(); mirror.dispose(); },
    };
}

/** A textarea with line numbers and, on touch screens, a row of the characters a phone keyboard hides. */
function createPlain(host, options, dotnet, { initial, stopSaving, cancelSave, scheduleSave }) {
    host.classList.add('editor-plain');
    const gutter = document.createElement('div');
    gutter.className = 'editor-gutter';
    gutter.setAttribute('aria-hidden', 'true');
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

    let marked = new Set();
    const drawGutter = () => {
        const count = area.value.split('\n').length;
        gutter.replaceChildren(...Array.from({ length: count }, (_, i) => {
            const number = document.createElement('span');
            number.textContent = i + 1;
            if (marked.has(i + 1)) { number.className = 'marked'; }
            return number;
        }));
        gutter.scrollTop = area.scrollTop;
    };
    const changed = () => { marked = new Set(); drawGutter(); scheduleSave(() => area.value); };
    const insert = (text) => document.execCommand('insertText', false, text); // unlike setRangeText, this keeps undo working

    const leave = tabLeavesAfterEscape();
    area.addEventListener('keydown', (e) => {
        if (leave(e)) { return; }
        if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) { e.preventDefault(); dotnet?.invokeMethodAsync('RunFromEditor'); }
        if (e.key === 'Tab' && !e.shiftKey) { e.preventDefault(); insert('    '); }
    });
    area.addEventListener('beforeinput', (e) => {
        if (e.isComposing) { return; }
        // A new line starts at the indentation of the line above, one step in after : or {
        if (e.inputType === 'insertLineBreak') {
            const line = area.value.slice(0, area.selectionStart).split('\n').at(-1);
            const indent = line.match(/^[ \t]*/)[0] + (/[:{]\s*$/.test(line) ? '    ' : '');
            if (indent) { e.preventDefault(); insert(`\n${indent}`); }
        } else if (e.inputType === 'insertText' && e.data && plainText(e.data) !== e.data) {
            e.preventDefault();
            insert(plainText(e.data));
        }
    });
    area.addEventListener('input', changed);
    area.addEventListener('scroll', () => { gutter.scrollTop = area.scrollTop; }, { passive: true });
    host.append(gutter, area);
    drawGutter();

    const keys = options.readOnly || !matchMedia('(pointer: coarse)').matches ? null : codeKeys({
        content: area,
        insert,
        selected: () => area.value.slice(area.selectionStart, area.selectionEnd),
        moveBack: (by) => { area.selectionStart = area.selectionEnd = area.selectionEnd - by; },
        focus: () => area.focus({ preventScroll: true }),
        blur: () => area.blur(),
    }, options, dotnet);
    return {
        kind: 'plain',
        getValue: () => area.value,
        setValue: (value) => { area.value = value ?? ''; marked = new Set(); drawGutter(); cancelSave(); },
        setLanguage: (language) => keys?.setLanguage(language),
        setMarkers: (markers) => { marked = new Set(markers.map((m) => m.line)); drawGutter(); },
        reveal: (line) => {
            const lines = area.value.split('\n');
            const offset = lines.slice(0, line - 1).reduce((sum, l) => sum + l.length + 1, 0);
            area.focus();
            area.setSelectionRange(offset, offset + (lines[line - 1]?.length ?? 0));
        },
        dispose: () => { stopSaving(); keys?.dispose(); gutter.remove(); area.remove(); },
    };
}

// '|' is where the cursor ends up.
const keysFor = {
    python: ['(|)', '"|"', ':', '=', '[|]', '{|}', '_', '#', '<', '>', '+', '-', '*', '/', '%', "'|'"],
    javascript: ['(|)', '{|}', ';', '"|"', '=', '=>', '[|]', '.', '`|`', '$', '<', '>', '+', '-', '*', '/', '!', '&&', '||', "'|'"],
    typescript: ['(|)', '{|}', ';', ':', '"|"', '=', '=>', '[|]', '.', '`|`', '$', '<', '>', '+', '-', '*', '/', '!', '&&', '||', "'|'"],
    html: ['<', '>', '/', '"|"', '=', '<|>', '!', '-', '#', '.'],
    css: ['{|}', ':', ';', '.', '#', '-', '%', '(|)', ',', '"|"', '@'],
    csharp: ['(|)', '{|}', ';', '"|"', '=', '[|]', '<', '>', '.', '=>', '_', '+', '-', '*', '/', '%', '!', '&&', '||', "'|'", '$"|"'],
};

/** The row of keys. It sits right above the on-screen keyboard while the code has the focus. */
function codeKeys(code, options, dotnet) {
    const row = document.createElement('div');
    row.className = 'code-keys';
    row.setAttribute('role', 'toolbar');
    row.setAttribute('aria-label', options.keysLabel);
    row.hidden = true;

    const add = (text, label, press) => {
        const key = document.createElement('button');
        key.type = 'button';
        key.tabIndex = -1;
        key.textContent = text;
        if (label) { key.setAttribute('aria-label', label); }
        key.addEventListener('mousedown', (e) => e.preventDefault()); // keeps the focus, and so the keyboard
        key.addEventListener('click', () => { code.focus(); press(); });
        row.append(key);
    };
    const setLanguage = (language) => {
        row.replaceChildren();
        add('\u21e5', options.indentLabel, () => code.insert('    '));
        for (const spec of keysFor[language] ?? keysFor.python) {
            const at = spec === '||' ? -1 : spec.indexOf('|');
            const text = at < 0 ? spec : spec.slice(0, at) + spec.slice(at + 1);
            add(text, null, () => {
                const chosen = code.selected();
                code.insert(at < 0 ? spec : spec.slice(0, at) + chosen + spec.slice(at + 1));
                if (at >= 0) { code.moveBack(spec.length - 1 - at); }
            });
        }
        if (options.runLabel) {
            const run = document.createElement('button');
            run.type = 'button';
            run.tabIndex = -1;
            run.className = 'code-key-run';
            run.textContent = options.runLabel;
            run.addEventListener('mousedown', (e) => e.preventDefault());
            run.addEventListener('click', () => { code.blur(); dotnet?.invokeMethodAsync('RunFromEditor'); });
            row.append(run);
        }
    };
    setLanguage(options.language);

    // iOS lays the keyboard over the page, so the row follows the part that can still be seen.
    const view = window.visualViewport;
    const place = () => { row.style.top = `${view.offsetTop + view.height - row.offsetHeight}px`; };
    const show = () => { row.hidden = false; place(); };
    const hide = () => { row.hidden = true; };
    code.content.addEventListener('focus', show);
    code.content.addEventListener('blur', hide);
    view.addEventListener('resize', place);
    view.addEventListener('scroll', place);
    document.body.append(row);
    return {
        setLanguage,
        dispose: () => { view.removeEventListener('resize', place); view.removeEventListener('scroll', place); row.remove(); },
    };
}

export function takePending(editor) { return editor.takePending(); }
export function getValue(editor) { return editor.getValue(); }
export function setValue(editor, value, key) { editor.setValue(value); clearDraft(key); }
export function setLanguage(editor, language) { editor.setLanguage(language); }
export function setMarkers(editor, markers) { editor.setMarkers(markers); }
export function reveal(editor, line, column) { editor.reveal(line, column); }
export function kind(editor) { return editor.kind; }
export function dispose(editor) { editor?.dispose(); }
