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