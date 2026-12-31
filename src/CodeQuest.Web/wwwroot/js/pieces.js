/** Scrolls the marked gap between the top bar and the tray, if it isn't there already. */
export function showMarkedGap(board) {
    // The piece just placed has left the tray, and took the keyboard focus with it.
    if (document.activeElement === document.body) {
        const next = board?.querySelector('.gap.active') ? board.querySelector('.piece') : board?.closest('.bench')?.querySelector('.bench-actions .btn');
        next?.focus({ preventScroll: true });
    }
    const gap = board?.querySelector('.gap.active')?.getBoundingClientRect();
    if (!gap) { return; }
    const top = 90;
    const bottom = board.querySelector('.pieces-tray').getBoundingClientRect().top - 8;
    const by = gap.bottom > bottom ? gap.bottom - bottom : gap.top < top ? gap.top - top : 0;
    if (by) { window.scrollBy({ top: by, behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth' }); }
}

export function showLine(board, line) {
    board?.querySelectorAll('.pieces-code li')[line - 1]?.scrollIntoView({ block: 'center' });
}

const draft = (key) => `codequest:pieces:${key}`;

/** Which piece each gap holds, or null when nothing was kept. */
export function load(key) {
    try { return JSON.parse(localStorage.getItem(draft(key))); } catch { return null; }
}

export function save(key, placed) {
    try {
        if (placed.some((p) => p !== null)) { localStorage.setItem(draft(key), JSON.stringify(placed)); } else { localStorage.removeItem(draft(key)); }
    } catch { /* storage may be blocked */ }
}
