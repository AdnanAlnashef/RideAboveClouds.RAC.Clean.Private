(function (window) {
    'use strict';

    var STORAGE_KEY = 'rac_lang';
    var currentLang = 'en';
    var pendingLang = null;

    /* App name — always English regardless of UI language */
    var BRAND_KEYS = {
        'app_brand_name': true,
        'app_document_title': true,
        'layout_brand': true,
        'layout_dash_title': true,
        'layout_footer_copyright': true,
        'auth_brand_name': true,
        'auth_page_title': true,
        'home_title': true,
        'app_title_prefix_dash': true
    };

    function getStoredLang() {
        try {
            return localStorage.getItem(STORAGE_KEY) || 'en';
        } catch (e) {
            return 'en';
        }
    }

    function getDictionary(lang) {
        if (lang === 'ar') {
            return window.RAC_I18N_AR || {};
        }
        return window.RAC_I18N_EN || {};
    }

    function isBrandKey(key) {
        return !!(key && (BRAND_KEYS[key] || key.indexOf('brand_') === 0));
    }

    function getEnDictionary() {
        return window.RAC_I18N_EN || {};
    }

    function resolveText(key, dict) {
        if (isBrandKey(key)) {
            var enDict = getEnDictionary();
            return enDict[key] !== undefined ? enDict[key] : key;
        }
        if (dict[key] !== undefined) {
            return dict[key];
        }
        var enDict = getEnDictionary();
        return enDict[key] !== undefined ? enDict[key] : key;
    }

    function t(key) {
        return resolveText(key, getDictionary(currentLang));
    }

    function applyBrandLock(el) {
        el.setAttribute('lang', 'en');
        el.setAttribute('dir', 'ltr');
    }

    function applyDir(lang) {
        var html = document.documentElement;
        html.setAttribute('lang', lang);
        html.setAttribute('dir', lang === 'ar' ? 'rtl' : 'ltr');
    }

    function updateTexts() {
        var dict = getDictionary(currentLang);

        document.querySelectorAll('[data-i18n]').forEach(function (el) {
            var key = el.getAttribute('data-i18n');
            el.textContent = resolveText(key, dict);
            if (isBrandKey(key)) {
                applyBrandLock(el);
            }
        });

        document.querySelectorAll('[data-i18n-brand]').forEach(function (el) {
            var key = el.getAttribute('data-i18n-brand') || 'app_brand_name';
            el.textContent = resolveText(key, dict);
            applyBrandLock(el);
        });

        document.querySelectorAll('[data-i18n-placeholder]').forEach(function (el) {
            var key = el.getAttribute('data-i18n-placeholder');
            var text = resolveText(key, dict);
            if (text !== undefined) {
                el.setAttribute('placeholder', text);
            }
        });

        document.querySelectorAll('[data-i18n-title]').forEach(function (el) {
            var key = el.getAttribute('data-i18n-title');
            var text = resolveText(key, dict);
            if (text !== undefined) {
                el.setAttribute('title', text);
            }
        });

        document.querySelectorAll('[data-i18n-aria]').forEach(function (el) {
            var key = el.getAttribute('data-i18n-aria');
            var text = resolveText(key, dict);
            if (text !== undefined) {
                el.setAttribute('aria-label', text);
            }
        });

        var toggleBtn = document.getElementById('rac-lang-toggle');
        if (toggleBtn) {
            var labelKey = currentLang === 'ar' ? 'lang_toggle_en' : 'lang_toggle_ar';
            var labelEl = toggleBtn.querySelector('[data-i18n="lang_toggle_label"]');
            if (labelEl && dict[labelKey] !== undefined) {
                labelEl.textContent = dict[labelKey];
            } else if (dict[labelKey] !== undefined) {
                toggleBtn.setAttribute('title', dict[labelKey]);
            }
        }

        document.dispatchEvent(new CustomEvent('rac:i18n-updated', { detail: { lang: currentLang } }));
    }

    function switchLanguage(lang) {
        if (lang !== 'en' && lang !== 'ar') return;
        currentLang = lang;
        try {
            localStorage.setItem(STORAGE_KEY, lang);
        } catch (e) { /* ignore */ }
        applyDir(lang);
        updateTexts();
    }

    function getCurrentLang() {
        return currentLang;
    }

    function getOppositeLang() {
        return currentLang === 'ar' ? 'en' : 'ar';
    }

    function showLangModal(targetLang) {
        pendingLang = targetLang;
        var overlay = document.getElementById('rac-lang-modal');
        if (!overlay) return;
        var msg = document.getElementById('rac-lang-modal-message');
        if (msg) {
            msg.textContent = t('lang_switch_confirm');
        }
        var title = document.getElementById('rac-lang-modal-title');
        if (title) {
            title.textContent = t('lang_switch_title');
        }
        var confirmBtn = document.getElementById('rac-lang-modal-confirm');
        if (confirmBtn) {
            confirmBtn.textContent = t('common_confirm');
        }
        var cancelBtn = document.getElementById('rac-lang-modal-cancel');
        if (cancelBtn) {
            cancelBtn.textContent = t('common_cancel');
        }
        overlay.style.display = 'flex';
    }

    function hideLangModal() {
        pendingLang = null;
        var overlay = document.getElementById('rac-lang-modal');
        if (overlay) {
            overlay.style.display = 'none';
        }
    }

    function requestLanguageSwitch() {
        showLangModal(getOppositeLang());
    }

    function init() {
        currentLang = getStoredLang();
        if (currentLang !== 'en' && currentLang !== 'ar') {
            currentLang = 'en';
        }
        applyDir(currentLang);
        updateTexts();

        var toggleBtn = document.getElementById('rac-lang-toggle');
        if (toggleBtn) {
            toggleBtn.addEventListener('click', function (e) {
                e.preventDefault();
                requestLanguageSwitch();
            });
        }

        var confirmBtn = document.getElementById('rac-lang-modal-confirm');
        if (confirmBtn) {
            confirmBtn.addEventListener('click', function () {
                if (pendingLang) {
                    switchLanguage(pendingLang);
                }
                hideLangModal();
            });
        }

        var cancelBtn = document.getElementById('rac-lang-modal-cancel');
        if (cancelBtn) {
            cancelBtn.addEventListener('click', hideLangModal);
        }

        var overlay = document.getElementById('rac-lang-modal');
        if (overlay) {
            overlay.addEventListener('click', function (e) {
                if (e.target === overlay) {
                    hideLangModal();
                }
            });
        }
    }

    window.RacI18n = {
        init: init,
        t: t,
        switchLanguage: switchLanguage,
        updateTexts: updateTexts,
        getCurrentLang: getCurrentLang,
        getOppositeLang: getOppositeLang,
        requestLanguageSwitch: requestLanguageSwitch
    };

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})(window);
