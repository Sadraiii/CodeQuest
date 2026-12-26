// On narrow screens the rows of tabs scroll sideways. Keeps the selected tab in view.
(() => {
    const show = tab => {
        const row = tab.parentElement;
        if (row.scrollWidth > row.clientWidth) {
            row.scrollLeft = tab.offsetLeft - row.offsetLeft - (row.clientWidth - tab.offsetWidth) / 2;
        }
    };
    const showAll = () => document.querySelectorAll(".tab.active, .subtab.active").forEach(show);

    new MutationObserver(changes => {
        if (changes.some(c => c.type === "attributes"
            ? c.target.matches(".tab.active, .subtab.active")
            : [...c.addedNodes].some(n => n.nodeType === 1 && (n.matches(".tabs, .subtabs") || n.querySelector(".tabs, .subtabs"))))) {
            showAll();
        }
    }).observe(document.documentElement, { subtree: true, childList: true, attributes: true, attributeFilter: ["class"] });

    showAll();
})();
