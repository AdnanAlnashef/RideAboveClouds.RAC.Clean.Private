(function (window) {
    'use strict';

    var DEBOUNCE_MS = 320;
    var MIN_QUERY_LEN = 2;
    var searchUrl = '/DashBord/Search';
    var debounceTimer = null;
    var activeIndex = -1;
    var currentResults = [];

    var typeIcons = {
        trip: '🚴',
        track: '🛤',
        user: '👤',
        'payment-point': '💳',
        'trip-request': '📋',
        shop: '🏪',
        governorate: '🗺',
        area: '📍',
        'rider-package': '📦',
        'shop-package': '🛍',
        subscription: '🎫'
    };

    function t(key, fallback) {
        return (window.RacI18n && RacI18n.t(key)) || fallback || key;
    }

    function getEl(id) {
        return document.getElementById(id);
    }

    function escapeHtml(text) {
        var div = document.createElement('div');
        div.textContent = text || '';
        return div.innerHTML;
    }

    function renderResults(items) {
        var dropdown = getEl('rac-search-dropdown');
        if (!dropdown) return;

        currentResults = items || [];
        activeIndex = -1;

        if (!currentResults.length) {
            dropdown.innerHTML = '<div class="search-empty" data-i18n="layout_search_no_results">' +
                escapeHtml(t('layout_search_no_results', 'No results found')) + '</div>';
            dropdown.classList.add('open');
            return;
        }

        dropdown.innerHTML = currentResults.map(function (item, idx) {
            var icon = typeIcons[item.type] || '🔍';
            var cat = t(item.categoryI18nKey, item.categoryI18nKey);
            return '<a href="' + escapeHtml(item.url) + '" class="search-dropdown-item" data-index="' + idx + '" role="option">' +
                '<span class="search-item-icon">' + icon + '</span>' +
                '<span class="search-item-body">' +
                '<div class="search-item-title">' + escapeHtml(item.title) + '</div>' +
                '<div class="search-item-sub">' + escapeHtml(item.subtitle) + '</div>' +
                '</span>' +
                '<span class="search-item-cat">' + escapeHtml(cat) + '</span>' +
                '</a>';
        }).join('');

        dropdown.classList.add('open');
    }

    function showLoading() {
        var dropdown = getEl('rac-search-dropdown');
        if (!dropdown) return;
        dropdown.innerHTML = '<div class="search-loading" data-i18n="layout_search_loading">' +
            escapeHtml(t('layout_search_loading', 'Searching…')) + '</div>';
        dropdown.classList.add('open');
    }

    function hideDropdown() {
        var dropdown = getEl('rac-search-dropdown');
        if (dropdown) {
            dropdown.classList.remove('open');
            dropdown.innerHTML = '';
        }
        activeIndex = -1;
        currentResults = [];
    }

    function setActiveIndex(index) {
        var dropdown = getEl('rac-search-dropdown');
        if (!dropdown) return;

        var items = dropdown.querySelectorAll('.search-dropdown-item');
        items.forEach(function (el, i) {
            el.classList.toggle('active', i === index);
        });
        activeIndex = index;

        if (index >= 0 && items[index]) {
            items[index].scrollIntoView({ block: 'nearest' });
        }
    }

    function performSearch(query) {
        if (query.length < MIN_QUERY_LEN) {
            hideDropdown();
            return;
        }

        showLoading();

        fetch(searchUrl + '?q=' + encodeURIComponent(query), {
            headers: { 'Accept': 'application/json' },
            credentials: 'same-origin'
        })
            .then(function (res) {
                if (!res.ok) throw new Error('Search failed');
                return res.json();
            })
            .then(function (data) {
                renderResults(data);
            })
            .catch(function () {
                var dropdown = getEl('rac-search-dropdown');
                if (dropdown) {
                    dropdown.innerHTML = '<div class="search-empty">' +
                        escapeHtml(t('layout_search_error', 'Search unavailable')) + '</div>';
                    dropdown.classList.add('open');
                }
            });
    }

    function init() {
        var input = getEl('rac-search-input');
        var container = getEl('rac-global-search');
        if (!input || !container) return;

        input.addEventListener('input', function () {
            clearTimeout(debounceTimer);
            var query = input.value.trim();
            debounceTimer = setTimeout(function () {
                performSearch(query);
            }, DEBOUNCE_MS);
        });

        input.addEventListener('keydown', function (e) {
            var dropdown = getEl('rac-search-dropdown');
            if (!dropdown || !dropdown.classList.contains('open')) return;

            var items = dropdown.querySelectorAll('.search-dropdown-item');
            if (!items.length) return;

            if (e.key === 'ArrowDown') {
                e.preventDefault();
                setActiveIndex(Math.min(activeIndex + 1, items.length - 1));
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                setActiveIndex(Math.max(activeIndex - 1, 0));
            } else if (e.key === 'Enter' && activeIndex >= 0) {
                e.preventDefault();
                items[activeIndex].click();
            } else if (e.key === 'Escape') {
                hideDropdown();
                input.blur();
            }
        });

        document.addEventListener('click', function (e) {
            if (!container.contains(e.target)) {
                hideDropdown();
            }
        });

        input.addEventListener('focus', function () {
            if (input.value.trim().length >= MIN_QUERY_LEN && currentResults.length) {
                getEl('rac-search-dropdown').classList.add('open');
            }
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})(window);
