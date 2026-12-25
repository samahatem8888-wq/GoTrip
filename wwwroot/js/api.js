/*
  GoTrip | API layer (Phase II)

  Every page used to read its data from js/data.js. Now the data comes from
  the PHP server: each function below sends a request with fetch(), the PHP
  endpoint answers with JSON, and the page renders the result.

  Every answer has the same shape:
      success: { "success": true,  "data": { ... } }
      failure: { "success": false, "message": "...", "errors": { field: "..." } }
*/

/* The catalogue the pages share. The server fills it when the page loads. */
const GoTripData = {
    destinations: [],
    hotels: [],
    flights: []
};

const GoTripApi = {
    /* index.html sits in the project root, the other pages are in /pages. */
    base: document.body.dataset.page === 'index' ? 'api/' : '../api/',

    async request(path, options = {}) {
        const settings = {
            method: options.method || 'GET',
            credentials: 'same-origin',
            headers: { Accept: 'application/json' }
        };

        if (options.body !== undefined) {
            settings.headers['Content-Type'] = 'application/json';
            settings.body = JSON.stringify(options.body);
        }

        let response;
        try {
            response = await fetch(GoTripApi.base + path, settings);
        } catch (error) {
            throw new Error('Cannot reach the server. Start Apache and MySQL in the XAMPP Control Panel.');
        }

        let payload;
        try {
            payload = await response.json();
        } catch (error) {
            throw new Error('The server answered with status ' + response.status + ' instead of JSON.');
        }

        if (!payload.success) {
            const problem = new Error(payload.message || 'The request failed.');
            problem.errors = payload.errors || {};
            problem.status = response.status;
            throw problem;
        }

        return payload.data;
    },

    get(path) {
        return GoTripApi.request(path);
    },

    post(path, body) {
        return GoTripApi.request(path, { method: 'POST', body: body || {} });
    }
};
