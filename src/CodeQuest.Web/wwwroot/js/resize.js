// Resizes the code editor on computers: drag a [data-resize] handle, or focus it and use the arrow keys.
// Blazor redraws the pages, so the handles are found by delegation and the sizes live on <html>.
(() => {
    const root = document.documentElement;
    const sizes = {
        height: { key: 'codequest:editor-height', variable: '--editor-height', flag: 'editorHeight', min: 200, max: 900, step: 20, unit: 'px' },
        width: { key: 'codequest:editor-width', variable: '--editor-width', flag: 'editorWidth', min: 35, max: 75, step: 2, unit: '%' },
    };

    const read = (size) => { try { return Number(localStorage.getItem(size.key)) || null; } catch { return null; } };
    const clamp = (size, value) => Math.round(Math.min(size.max, Math.max(size.min, value)));

    function apply(size, value) {
        if (value === null) {
            root.style.removeProperty(size.variable);
            delete root.dataset[size.flag];
        } else {
            root.style.setProperty(size.variable, `${value}${size.unit}`);
            root.dataset[size.flag] = '';
        }
    }

    function set(size, value, handle) {
        const next = value === null ? null : clamp(size, value);
        apply(size, next);
        try {
            if (next === null) { localStorage.removeItem(size.key); } else { localStorage.setItem(size.key, next); }
        } catch { /* storage may be blocked */ }
        if (handle) { describe(size, handle); }
    }

    /** The size on screen now, which is where a drag or a key press starts from. */
    function current(size, handle) {
        if (size === sizes.height) {
            const editors = handle.parentElement.querySelectorAll('.code-editor');
            const shown = [...editors].find((e) => e.offsetParent !== null);
            return shown?.offsetHeight ?? size.min;
        }
        const bench = handle.closest('.playground-bench');
        return (bench.querySelector('.playground-code').offsetWidth / bench.clientWidth) * 100;
    }

    function describe(size, handle) {
        handle.setAttribute('aria-valuemin', size.min);
        handle.setAttribute('aria-valuemax', size.max);
        handle.setAttribute('aria-valuenow', clamp(size, current(size, handle)));
    }

    const handleOf = (event) => event.target.closest?.('[data-resize]');

    document.addEventListener('pointerdown', (e) => {
        const handle = handleOf(e);
        if (!handle || e.button !== 0) { return; }
        e.preventDefault();
        handle.focus({ preventScroll: true });
        const size = sizes[handle.dataset.resize];
        const vertical = size === sizes.height;
        const from = vertical ? e.clientY : e.clientX;
        const start = current(size, handle);
        const whole = vertical ? 0 : handle.closest('.playground-bench').clientWidth;
        handle.setPointerCapture(e.pointerId);
        const move = (m) => set(size, start + (vertical ? m.clientY - from : ((m.clientX - from) / whole) * 100), handle);
        const end = () => {
            handle.removeEventListener('pointermove', move);
            handle.removeEventListener('lostpointercapture', end);
        };
        handle.addEventListener('pointermove', move);
        handle.addEventListener('lostpointercapture', end);
    });

    document.addEventListener('keydown', (e) => {
        const handle = handleOf(e);
        if (!handle) { return; }
        const size = sizes[handle.dataset.resize];
        const [less, more] = size === sizes.height ? ['ArrowUp', 'ArrowDown'] : ['ArrowLeft', 'ArrowRight'];
        const value = e.key === less ? current(size, handle) - size.step
            : e.key === more ? current(size, handle) + size.step
            : e.key === 'Home' ? size.min
            : e.key === 'End' ? size.max
            : e.key === 'Enter' ? null
            : undefined;
        if (value === undefined) { return; }
        e.preventDefault();
        set(size, value, handle);
    });

    document.addEventListener('dblclick', (e) => {
        const handle = handleOf(e);
        if (handle) { set(sizes[handle.dataset.resize], null, handle); }
    });

    document.addEventListener('focusin', (e) => {
        const handle = handleOf(e);
        if (handle) { describe(sizes[handle.dataset.resize], handle); }
    });

    for (const size of Object.values(sizes)) {
        const kept = read(size);
        apply(size, kept === null ? null : clamp(size, kept));
    }
})();
