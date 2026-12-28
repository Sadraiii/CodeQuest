// The few things the web page needs from the phone around it.
window.codeQuestMobile = {
    init(app, language) {
        document.documentElement.lang = language;
        // A web view can't print by itself; certificates use the system print sheet.
        window.print = () => app.invokeMethodAsync('PrintPage');
        const theme = () => app.invokeMethodAsync('ThemeChanged', window.codequestTheme.get());
        if (this.theme) { window.removeEventListener('codequest:theme', this.theme); }
        this.theme = theme;
        window.addEventListener('codequest:theme', theme);
        theme();
    },
};
