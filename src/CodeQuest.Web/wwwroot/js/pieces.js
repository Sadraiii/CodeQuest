/** Scrolls the marked gap between the top bar and the tray, if it isn't there already. */
export function showMarkedGap(board) {
    // The piece just placed has left the tray, and took the keyboard focus with it.
    if (document.activeElement === document.body) { board?.querySelector('.piece')?.focus({ preventScroll: true }); }
    const gap = board?.querySelector('.gap.active')?.getBoundingClientRect();
    if (!gap) { return; }
    const top = 90;
    const bottom = board.querySelector('.pieces-tray').getBoundingClientRect().top - 8;
    const by = gap.bottom > bottom ? gap.bottom - bottom : gap.top < top ? gap.top - top : 0;
    if (by) { window.scrollBy({ top: by, behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth' }); }
}
