window.htiUi = {
    applyThemeAndDir: function (lang, dir, isDark, persist) {
        document.documentElement.lang = lang;
        document.documentElement.dir = dir;
        document.documentElement.setAttribute('data-theme', isDark ? 'dark' : 'light');
        document.body.classList.toggle('hti-dark', isDark);
        document.body.classList.toggle('hti-light', !isDark);

        const bsLink = document.getElementById('hti-bootstrap-css');
        if (bsLink) {
            bsLink.href = dir === 'rtl'
                ? '/lib/bootstrap/dist/css/bootstrap.rtl.min.css'
                : '/lib/bootstrap/dist/css/bootstrap.min.css';
        }

        if (persist) {
            try {
                localStorage.setItem('hti_lang', lang);
                localStorage.setItem('hti_theme', isDark ? 'dark' : 'light');
            } catch (e) { }
        }
    },
    getPreferences: function () {
        try {
            return {
                lang: localStorage.getItem('hti_lang') || 'ar',
                isDark: localStorage.getItem('hti_theme') === 'dark'
            };
        } catch (e) {
            return { lang: 'ar', isDark: false };
        }
    }
};
