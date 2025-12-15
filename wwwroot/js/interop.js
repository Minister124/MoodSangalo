window.themeManager = {
    setTheme: function (theme) {
        document.documentElement.setAttribute('data-theme', theme);
        localStorage.setItem('theme', theme);
    },

    getTheme: function () {
        return localStorage.getItem('theme') || 'dark';
    },

    initTheme: function () {
        const savedTheme = this.getTheme();
        this.setTheme(savedTheme);
    }
};
// Initialize theme on page load
window.themeManager.initTheme();

window.downloadFile = function (filename, dataUrl) {
    const link = document.createElement("a");
    link.href = dataUrl;
    link.download = filename;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};