// Applies the chosen theme before the page paints. "auto" follows the device.
(() => {
    const key = 'codequest:theme';
    const read = () => { try { return localStorage.getItem(key) ?? 'auto'; } catch { return 'auto'; } };
    const apply = (theme) => {
        if (theme === 'light' || theme === 'dark') { document.documentElement.dataset.theme = theme; }
        else { delete document.documentElement.dataset.theme; }
        window.dispatchEvent(new Event('codequest:theme'));
    };
    const device = matchMedia('(prefers-color-scheme: dark)');
    device.addEventListener('change', () => window.dispatchEvent(new Event('codequest:theme')));
    window.codequestTheme = {
        get: read,
        set: (theme) => { try { localStorage.setItem(key, theme); } catch { /* storage may be blocked */ } apply(theme); },
        isDark: () => { const t = read(); return t === 'dark' || (t !== 'light' && device.matches); },
    };
    apply(read());
})();
