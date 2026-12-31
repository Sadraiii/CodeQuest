// Going back to a page returns to the place you left it at. The pages are filled in after the browser has already tried
// to scroll, so on Back and Forward this waits until the page is tall enough again.
(() => {
    const places = new Map();
    const entry = () => `${history.state?._index ?? 0} ${location.pathname}`;
    let returning = 0;

    addEventListener("scroll", () => { if (!returning) { places.set(entry(), scrollY); } }, { passive: true });

    const stop = () => { returning = 0; };
    ["wheel", "touchstart", "pointerdown", "keydown"].forEach(name => addEventListener(name, stop, { passive: true, capture: true }));

    addEventListener("popstate", () => {
        const top = places.get(entry());
        if (top === undefined) { stop(); return; }

        const run = returning = performance.now();
        let heldSince;
        const step = now => {
            if (returning !== run) { return; }
            const reachable = document.documentElement.scrollHeight - innerHeight >= top - 1;
            if (reachable && Math.abs(scrollY - top) > 1) { scrollTo({ top, behavior: "instant" }); heldSince = undefined; }
            // The new page's heading takes the focus, and the scroll with it, a moment after the page is there.
            if (reachable) { heldSince ??= now; }
            if ((heldSince !== undefined && now - heldSince > 500) || now - run > 4000) { stop(); return; }
            requestAnimationFrame(step);
        };
        requestAnimationFrame(step);
    });
})();

// Opening one region folds the one above it. Keeps the heading that was tapped where it was on the screen.
(() => {
    document.addEventListener("click", e => {
        const button = e.target.closest?.(".course-fold button, .region-fold");
        if (!button) { return; }
        const top = button.getBoundingClientRect().top;
        const until = performance.now() + 600;
        let moved = false;
        const stop = () => { moved = true; };
        addEventListener("wheel", stop, { once: true, passive: true });
        addEventListener("touchstart", stop, { once: true, passive: true });
        const step = now => {
            if (moved || now > until || !button.isConnected) { return; }
            const off = button.getBoundingClientRect().top - top;
            if (Math.abs(off) > 1) { scrollBy({ top: off, behavior: "instant" }); }
            requestAnimationFrame(step);
        };
        requestAnimationFrame(step);
    }, true);
})();
