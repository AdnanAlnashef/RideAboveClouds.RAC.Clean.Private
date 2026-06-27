(function (window) {
    'use strict';

    var STORAGE_KEY = 'rac_theme';
    var DEFAULT_THEME = 'dark';

    function getTheme() {
        return document.documentElement.getAttribute('data-theme') === 'light' ? 'light' : 'dark';
    }

    function t(key, fallback) {
        return (window.RacI18n && RacI18n.t(key)) || fallback || key;
    }

    function updateToggleButtons(theme) {
        var isLight = theme === 'light';
        var titleKey = isLight ? 'layout_theme_dark' : 'layout_theme_light';
        var title = t(titleKey, isLight ? 'Dark mode' : 'Light mode');

        document.querySelectorAll('[data-rac-theme-toggle]').forEach(function (btn) {
            btn.setAttribute('title', title);
            btn.setAttribute('aria-label', title);
            btn.classList.toggle('is-light-active', isLight);

            var sun = btn.querySelector('.rac-theme-icon-sun');
            var moon = btn.querySelector('.rac-theme-icon-moon');
            if (sun) sun.hidden = isLight;
            if (moon) moon.hidden = !isLight;
        });
    }

    function applyTheme(theme, persist) {
        if (theme !== 'light' && theme !== 'dark') {
            theme = DEFAULT_THEME;
        }

        if (theme === 'light') {
            document.documentElement.setAttribute('data-theme', 'light');
        } else {
            document.documentElement.removeAttribute('data-theme');
        }

        if (persist !== false) {
            try {
                localStorage.setItem(STORAGE_KEY, theme);
            } catch (e) { /* ignore */ }
        }

        updateToggleButtons(theme);
        document.dispatchEvent(new CustomEvent('rac:theme-changed', { detail: { theme: theme } }));
    }

    function toggleTheme() {
        applyTheme(getTheme() === 'dark' ? 'light' : 'dark');
    }

    function animateButton(btn) {
        if (!btn) return;
        btn.classList.add('is-animating');
        window.setTimeout(function () {
            btn.classList.remove('is-animating');
        }, 350);
    }

    function init() {
        var stored;
        try {
            stored = localStorage.getItem(STORAGE_KEY);
        } catch (e) {
            stored = null;
        }

        if (stored === 'light' || stored === 'dark') {
            applyTheme(stored, false);
        } else {
            updateToggleButtons(getTheme());
        }

        document.querySelectorAll('[data-rac-theme-toggle]').forEach(function (btn) {
            btn.addEventListener('click', function (e) {
                e.preventDefault();
                animateButton(btn);
                toggleTheme();
            });
        });

        document.addEventListener('rac:i18n-updated', function () {
            updateToggleButtons(getTheme());
        });
    }

    window.RacTheme = {
        init: init,
        getTheme: getTheme,
        setTheme: applyTheme,
        toggle: toggleTheme
    };

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})(window);
