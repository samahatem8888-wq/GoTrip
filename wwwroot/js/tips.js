/*
  GoTrip | Travel tips (XML)

  This is the XML half of the project's AJAX. Every other page script uses
  js/api.js, which calls fetch() and reads response.json(). The tips endpoint
  answers with XML, so fetch() would not parse it: here the page uses
  XMLHttpRequest and reads the answer as a document.

  Two ways of getting the document are used on purpose:
    1. request.responseXML  - the browser parses the XML itself, but only when
                              the server sends an XML content type.
    2. new DOMParser()      - the fallback when responseXML is null, which is
                              what happens if a server ever sends XML as
                              text/html by mistake.
  The tips are drawn into #travel-tips on pages/about.html.
*/
const GoTripTips = {
    /* about.html sits in /pages, index.html in the project root. */
    endpoint: (document.body.dataset.page === 'index' ? 'api/' : '../api/') + 'tips.php',

    /* Turn the XML answer into a document, or throw if it is not XML. */
    parse(request) {
        if (request.responseXML && request.responseXML.documentElement) {
            return request.responseXML;
        }

        const parsed = new DOMParser().parseFromString(request.responseText, 'application/xml');
        if (parsed.getElementsByTagName('parsererror').length > 0) {
            throw new Error('The tips answer is not valid XML.');
        }
        return parsed;
    },

    /* Read <tip> elements into plain objects. */
    read(xml) {
        return Array.from(xml.getElementsByTagName('tip')).map((tip) => {
            const value = (name) => {
                const element = tip.getElementsByTagName(name)[0];
                return element ? element.textContent.trim() : '';
            };
            return {
                id: tip.getAttribute('id') || '',
                title: value('title'),
                category: value('category'),
                text: value('text')
            };
        });
    },

    /* Draw the tips with the same card style the About page already uses. */
    render(target, tips) {
        target.textContent = '';

        if (tips.length === 0) {
            const empty = document.createElement('p');
            empty.className = 'muted';
            empty.textContent = 'No travel tips are available right now.';
            target.appendChild(empty);
            return;
        }

        tips.forEach((tip) => {
            const card = document.createElement('article');
            card.className = 'value-card';
            card.setAttribute('data-tip', tip.id);

            const category = document.createElement('span');
            category.className = 'eyebrow';
            category.textContent = tip.category;

            const title = document.createElement('h3');
            title.textContent = tip.title;

            const text = document.createElement('p');
            text.textContent = tip.text;

            card.appendChild(category);
            card.appendChild(title);
            card.appendChild(text);
            target.appendChild(card);
        });
    },

    /* Show a readable message instead of leaving the page empty. */
    fail(target, message) {
        target.textContent = '';
        const notice = document.createElement('p');
        notice.className = 'muted';
        notice.textContent = message;
        target.appendChild(notice);
    },

    /* Ask api/tips.php for the XML feed and render it. */
    load() {
        const target = document.getElementById('travel-tips');
        if (!target) {
            return;
        }

        const request = new XMLHttpRequest();
        request.open('GET', GoTripTips.endpoint, true);
        request.setRequestHeader('Accept', 'application/xml');

        request.onreadystatechange = () => {
            if (request.readyState !== 4) {
                return;
            }

            if (request.status < 200 || request.status >= 300) {
                GoTripTips.fail(target, 'The travel tips could not be loaded (status ' + request.status + ').');
                return;
            }

            try {
                GoTripTips.render(target, GoTripTips.read(GoTripTips.parse(request)));
            }
            catch (error) {
                GoTripTips.fail(target, error.message || 'The travel tips could not be read.');
            }
        };

        request.onerror = () => {
            GoTripTips.fail(target, 'The travel tips could not be loaded. Check that Apache is running.');
        };

        request.send();
    }
};

GoTripTips.load();
