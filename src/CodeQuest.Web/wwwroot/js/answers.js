// After an answer, brings the verdict or the hint into view: on a phone it appears below the screen.
(() => {
    let answeredAt = -Infinity;
    document.addEventListener("click", e => {
        if (e.target.closest?.(".option")) { answeredAt = performance.now(); }
    }, true);

    new MutationObserver(changes => {
        if (performance.now() - answeredAt > 3000) { return; }
        for (const node of changes.flatMap(c => [...c.addedNodes])) {
            if (node.nodeType !== 1) { continue; }
            const verdict = node.matches(".battle-verdict, .feedback") ? node : node.querySelector(".battle-verdict, .feedback");
            if (verdict) {
                answeredAt = -Infinity;
                verdict.scrollIntoView({ block: "nearest", behavior: matchMedia("(prefers-reduced-motion: reduce)").matches ? "auto" : "smooth" });
                return;
            }
        }
    }).observe(document.documentElement, { subtree: true, childList: true });
})();
