/* Shared navigation, data loading, favorites and rendering helpers for GoTrip. */
const GoTrip = {
    /* Filled in by GoTrip.ready below: who is logged in and which places are saved. */
    user: null,
    favorites: new Set(),
    ready: null,

    /* localStorage is now only used for the unsaved planner draft. */
    get(key, fallback = []) {
        try {
            return JSON.parse(localStorage.getItem(key)) ?? fallback;
        }
        catch (error) {
            console.warn('Could not read saved draft:', error);
            return fallback;
        }
    },
    set(key, value) { localStorage.setItem(key, JSON.stringify(value)); },
    money(value) { return `$${Number(value).toLocaleString('en-US')}`; },
    destination(id) { return GoTripData.destinations.find(item => item.id === id); },
    destinationByName(name) {
        return GoTripData.destinations.find(item => item.name.toLowerCase() === String(name).toLowerCase());
    },
    hotel(id) { return GoTripData.hotels.find(item => item.id === id); },
    flight(id) { return GoTripData.flights.find(item => item.id === id); },
    query(name) { return new URLSearchParams(location.search).get(name); },
    toast(message) {
        const element = document.getElementById('toast');
        if (!element)
            return;
        element.textContent = message;
        element.classList.add('show');
        clearTimeout(GoTrip.toastTimer);
        GoTrip.toastTimer = setTimeout(() => element.classList.remove('show'), 3200);
    },
    isFavorite(id) { return GoTrip.favorites.has(id); },

    /* Saved places live in MySQL. POST api/favorites.php adds or removes one. */
    async toggleFavorite(id) {
        try {
            const result = await GoTripApi.post('favorites.php', { destination_id: id });
            GoTrip.favorites = new Set(result.ids);
            document.querySelectorAll(`[data-favorite="${id}"]`).forEach(button => {
                const saved = GoTrip.favorites.has(id);
                button.textContent = saved ? '♥' : '♡';
                button.setAttribute('aria-label', `${saved ? 'Remove' : 'Save'} ${button.dataset.favoriteName || 'this place'}`);
            });
            GoTrip.toast(result.added ? 'Added to your saved places.' : 'Removed from saved places.');
        }
        catch (error) {
            GoTrip.toast(error.message || 'Your saved places could not be updated.');
        }
    },
    destinationCard(item) {
        const saved = GoTrip.isFavorite(item.id);
        // Home is in the project root, while destination listing pages are inside /pages.
        // Build the details URL relative to the page that is currently rendering the card.
        const detailsPage = document.body.dataset.page === 'index'
            ? 'pages/destination-details.html'
            : 'destination-details.html';
        return `<article class="destination-card"><img src="${item.image}" alt="${item.name}" loading="lazy"><div class="destination-info"><p>${item.country} · ${item.type}</p><h3>${item.name}</h3><a class="btn btn-gold btn-small" href="${detailsPage}?id=${encodeURIComponent(item.id)}">Explore ↗</a><button class="favorite-toggle" data-favorite="${item.id}" data-favorite-name="${item.name}" aria-label="${saved ? 'Remove' : 'Save'} ${item.name}" style="position:absolute;right:0;bottom:4px;border:0;border-radius:50%;width:40px;height:40px;background:white;color:#c8553d">${saved ? '♥' : '♡'}</button></div></article>`;
    },
    bindFavorites(scope = document) {
        scope.querySelectorAll('[data-favorite]').forEach(button => button.addEventListener('click', () => {
            GoTrip.toggleFavorite(button.dataset.favorite);
        }));
    }
};
const page = document.body.dataset.page;
const isHome = page === 'index';
const base = isHome ? 'pages/' : '';
const navItems = [
    ['Home', isHome ? 'index.html' : '../index.html', 'index'],
    ['Destinations', `${base}destinations.html`, 'destinations'],
    ['Flights', `${base}flights.html`, 'flights'],
    ['Hotels', `${base}hotels.html`, 'hotels'],
    ['About', `${base}about.html`, 'about']
];

/* The account area of the navigation changes when someone logs in. */
function accountMarkup() {
    if (GoTrip.user) {
        const firstName = String(GoTrip.user.fullName || '').split(' ')[0];
        return `<span class="nav-account">Hi, ${firstName}</span><button class="nav-logout" id="logout-button" type="button">Log out</button>`;
    }
    return `<a class="nav-account" href="${base}login.html">Log in</a>`;
}

function renderChrome() {
    document.getElementById('site-header').innerHTML = `
<header class="site-header"><div class="container navbar">
  <a class="brand" href="${isHome ? 'index.html' : '../index.html'}"><span class="brand-mark">G</span>GoTrip</a>
  <button class="nav-toggle" id="nav-toggle" aria-label="Open navigation">☰</button>
  <nav class="nav-links" id="nav-links">${navItems.map(([label, url, key]) => `<a class="${page === key ? 'active' : ''}" href="${url}">${label}</a>`).join('')}<a class="${page === 'favorites' ? 'active' : ''}" href="${base}favorites.html">Saved places</a></nav>
  <div class="nav-actions">${accountMarkup()}<a class="btn btn-gold btn-small" href="${base}trip-planner.html">Plan a trip ↗</a></div>
</div></header>`;
    document.getElementById('site-footer').innerHTML = `
<footer class="footer"><div class="container"><div class="footer-grid"><div><a class="brand" style="color:white" href="${isHome ? 'index.html' : '../index.html'}"><span class="brand-mark">G</span>GoTrip</a><p style="max-width:340px;margin-top:18px">Discover places, compare travel options and create a trip that feels like yours.</p></div><div><h3>Explore</h3><p><a href="${base}destinations.html">Destinations</a></p><p><a href="${base}flights.html">Flights</a></p><p><a href="${base}hotels.html">Hotels</a></p></div><div><h3>GoTrip</h3><p><a href="${base}about.html">About us</a></p><p><a href="${base}contact.html">Contact</a></p><p><a href="${base}trip-planner.html">Trip planner</a></p></div></div><div class="footer-bottom">© 2026 GoTrip. University project demo — sample travel data only.</div></div></footer>`;
    document.getElementById('nav-toggle').addEventListener('click', () => document.getElementById('nav-links').classList.toggle('open'));
    const logoutButton = document.getElementById('logout-button');
    if (logoutButton) {
        logoutButton.addEventListener('click', async () => {
            try {
                await GoTripApi.post('auth/logout.php', {});
            }
            catch (error) {
                console.warn(error);
            }
            location.href = `${base}login.html`;
        });
    }
}
renderChrome();

/*
  One request to api/init.php brings back the destination catalogue, the
  logged-in user and the saved place ids. Pages wait for GoTrip.ready before
  they render anything that needs data.
*/
GoTrip.ready = (async () => {
    try {
        const data = await GoTripApi.get('init.php');
        GoTripData.destinations = data.destinations;
        GoTrip.user = data.user;
        GoTrip.favorites = new Set(data.favorites.ids || []);
    }
    catch (error) {
        GoTrip.toast(error.message || 'GoTrip data could not be loaded.');
    }
    renderChrome();
    return GoTrip;
})();

// Resolve every named destination/attraction to a real photograph.
// Primary source: the matching Wikipedia article. Fallback sources: Wikimedia
// Commons search and Openverse (Creative Commons image index). No AI imagery.
const GoTripWikiImages = (() => {
    const cache = new Map();
    const usedSources = new Set();
    const FALLBACK = (document.body.dataset.page === 'index' ? 'assets/images/' : '../assets/images/') + 'image-fallback.svg';

    function commonsSearch(query) {
        const params = new URLSearchParams({
            action: 'query',
            generator: 'search',
            gsrsearch: query,
            gsrnamespace: '6',
            gsrlimit: '18',
            prop: 'imageinfo',
            iiprop: 'url|mime',
            iiurlwidth: '1000',
            format: 'json',
            origin: '*'
        });
        return fetch('https://commons.wikimedia.org/w/api.php?' + params.toString())
            .then(r => { if (!r.ok) throw new Error('Commons search failed'); return r.json(); })
            .then(data => Object.values(data.query?.pages || {})
                .map(page => page.imageinfo?.[0])
                .filter(info => info && /^image\/(jpeg|png|webp)$/i.test(info.mime || ''))
                .map(info => info.thumburl || info.url)
                .filter(Boolean));
    }

    function openverseSearch(query) {
        const params = new URLSearchParams({ q: query, page_size: '20' });
        return fetch('https://api.openverse.org/v1/images/?' + params.toString())
            .then(r => { if (!r.ok) throw new Error('Openverse search failed'); return r.json(); })
            .then(data => (data.results || [])
                .map(item => item.thumbnail || item.url)
                .filter(Boolean));
    }

    async function candidatesFor(title, alt) {
        const queries = [...new Set([title, alt, `${title} landmark`, `${title} travel`].filter(Boolean))];
        const all = [];
        // Query serially to be considerate to Wikimedia's API.
        for (const query of queries) {
            try { all.push(...await commonsSearch(query)); } catch (_) {}
            if (all.length >= 18) break;
        }
        if (all.length < 3) {
            for (const query of queries.slice(0, 2)) {
                try { all.push(...await openverseSearch(query)); } catch (_) {}
                if (all.length >= 18) break;
            }
        }
        return [...new Set(all)];
    }

    async function resolve(img) {
        const raw = img.getAttribute('src') || '';
        if ((!raw.startsWith('wiki:') && !raw.startsWith('commons:') && !raw.startsWith('photo:')) || img.dataset.wikiLoading === '1') return;
        const isCuratedCommons = raw.startsWith('commons:');
        const isDirectPhoto = raw.startsWith('photo:');
        const title = raw.slice(isCuratedCommons ? 8 : (isDirectPhoto ? 6 : 5)).trim();
        if (isDirectPhoto) {
            img.dataset.wikiLoading = '1';
            img.src = title;
            img.dataset.photoSource = 'Dive Marsa Alam';
            img.dataset.photoResolved = '1';
            img.onerror = () => {
                img.onerror = null;
                img.src = FALLBACK;
                img.dataset.photoResolved = 'fallback';
            };
            return;
        }
        if (isCuratedCommons) {
            img.dataset.wikiLoading = '1';
            img.src = 'https://commons.wikimedia.org/wiki/Special:Redirect/file/' + encodeURIComponent(title).replace(/%20/g, '_');
            img.dataset.photoSource = 'Wikimedia Commons';
            img.dataset.photoResolved = '1';
            img.onerror = () => {
                img.onerror = null;
                img.src = FALLBACK;
                img.dataset.photoResolved = 'fallback';
            };
            return;
        }
        if (!title) return;
        img.dataset.wikiLoading = '1';
        const alt = img.getAttribute('alt') || title;

        try {
            let pending = cache.get(title);
            if (!pending) {
                pending = (async () => {
                    let articleImage = null;
                    try {
                        const response = await fetch('https://en.wikipedia.org/api/rest_v1/page/summary/' + encodeURIComponent(title.replace(/ /g, '_')));
                        if (response.ok) {
                            const data = await response.json();
                            articleImage = data.originalimage?.source || data.thumbnail?.source || null;
                        }
                    } catch (_) {}
                    const choices = articleImage ? [articleImage, ...await candidatesFor(title, alt)] : await candidatesFor(title, alt);
                    return choices;
                })();
                cache.set(title, pending);
            }
            const choices = await pending;
            const selected = choices.find(url => !usedSources.has(url));
            if (!selected) throw new Error('No unique photograph found');
            usedSources.add(selected);
            img.src = selected;
            img.dataset.photoSource = selected.includes('wikimedia.org') ? 'Wikimedia Commons' :
                selected.includes('wikipedia.org') ? 'Wikipedia' : 'Openverse';
            img.dataset.photoResolved = '1';
            img.onerror = () => {
                const next = choices.find(url => !usedSources.has(url));
                if (next) {
                    usedSources.add(next);
                    img.src = next;
                } else {
                    img.onerror = null;
                    img.src = FALLBACK;
                    img.dataset.photoResolved = 'fallback';
                }
            };
        } catch (error) {
            // Keep layout intact and use a visible fallback only if all real-photo
            // sources have no matching result or are temporarily unreachable.
            img.src = FALLBACK;
            img.dataset.photoResolved = 'fallback';
            img.alt = alt + ' (photograph temporarily unavailable)';
        }
    }

    function scan(root = document) {
        if (root.matches?.('img[src^="wiki:"], img[src^="commons:"], img[src^="photo:"]')) resolve(root);
        root.querySelectorAll?.('img[src^="wiki:"], img[src^="commons:"], img[src^="photo:"]').forEach(resolve);
    }
    const observer = new MutationObserver(records => records.forEach(record => {
        record.addedNodes.forEach(node => {
            if (node.nodeType === 1) scan(node);
        });
        if (record.type === 'attributes' && record.target.matches?.('img[src^="wiki:"], img[src^="commons:"], img[src^="photo:"]')) {
            record.target.dataset.wikiLoading = '';
            resolve(record.target);
        }
    }));
    observer.observe(document.documentElement, { childList: true, subtree: true, attributes: true, attributeFilter: ['src'] });
    document.addEventListener('DOMContentLoaded', () => scan());
    scan();
    return { scan };
})();
