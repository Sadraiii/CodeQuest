// The part of a backup that lives in the browser: its copies of unfinished code, with their times, and the theme.
const kept = (key) => ['codequest:draft:', 'codequest:draft-at:', 'codequest:pieces:'].some((prefix) => key.startsWith(prefix));

const keys = () => { try { return Object.keys(localStorage).filter(kept); } catch { return []; } };

/** As bytes, because drafts can be larger than one message to the server may be. */
export function collect() {
    const drafts = Object.fromEntries(keys().map((key) => [key, localStorage.getItem(key)]));
    return new TextEncoder().encode(JSON.stringify({ theme: window.codequestTheme.get(), drafts }));
}

/** Replaces what is kept here with what `collect` returned earlier, here or elsewhere. */
export function apply(state) {
    try {
        keys().forEach((key) => localStorage.removeItem(key));
        Object.entries(state.drafts).filter(([key]) => kept(key)).forEach(([key, value]) => localStorage.setItem(key, value));
    } catch { /* storage may be blocked or full */ }
    window.codequestTheme.set(['light', 'dark'].includes(state.theme) ? state.theme : 'auto');
}

export function download(name, bytes) {
    const link = document.createElement('a');
    link.href = URL.createObjectURL(new Blob([bytes], { type: 'application/json' }));
    link.download = name;
    link.click();
    setTimeout(() => URL.revokeObjectURL(link.href), 60_000);
}
