// What a lesson or code task needs from the browser when it fills a phone's screen.
window.player = {
    phone: () => matchMedia("(max-width: 820px), (max-height: 500px) and (pointer: coarse)").matches,

    // To the start of the part of a code task that was just opened. Its button is gone, so the focus moves along.
    toTop() {
        if (!this.phone()) { return; }
        window.scrollTo(0, 0);
        if (document.activeElement === document.body) {
            document.querySelector("[data-part=lint] #ask-lint h2, .part-switch [aria-pressed=true]")?.focus({ preventScroll: true });
        }
    },

    showCheck() {
        document.querySelector(".quick-check")?.scrollIntoView({ behavior: matchMedia("(prefers-reduced-motion: reduce)").matches ? "auto" : "smooth" });
    },

    // On a phone what just appeared may be behind the bar at the bottom. Scrolls no further than it takes.
    reveal(element) {
        if (!this.phone() || !element) { return; }
        element.scrollIntoView({ block: "nearest", behavior: matchMedia("(prefers-reduced-motion: reduce)").matches ? "auto" : "smooth" });
    },

    // Elsewhere the page itself says that the lesson is cleared.
    openCard(card) {
        if (!this.phone() || !card?.showModal) { return; }
        card.addEventListener("close", () => document.querySelector(".lesson-step-title")?.focus());
        card.addEventListener("click", (e) => { if (e.target === card && e.offsetY < 0) { card.close(); } });
        card.showModal();
    },

    // A question that has to be answered first, on any screen. A tap beside it closes it.
    ask(dialog) {
        if (!dialog?.showModal || dialog.open) { return; }
        dialog.onclick = (e) => { if (e.target === dialog && e.offsetY < 0) { dialog.close(); } };
        dialog.showModal();
    },
};

// Holding Enter down presses a button once. Otherwise it goes on to press the button that took its place, such as Pay after Buy.
document.addEventListener("keydown", (e) => {
    if (e.repeat && e.key === "Enter" && e.target.closest?.("button")) { e.preventDefault(); }
});
