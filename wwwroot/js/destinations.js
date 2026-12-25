/*
  Destination search and filters.
  The search text and both filters are sent to api/destinations.php, so MySQL
  does the filtering and the browser only draws the answer.
*/
const list = document.getElementById('destination-list');
const search = document.getElementById('destination-search');
const type = document.getElementById('destination-type');
const budget = document.getElementById('destination-budget');
let latestRequest = 0;
let typingTimer;

function emptyState() {
    return '<div class="empty-state"><h3>No exact matches</h3><p>Try removing one filter or searching by a city or country name.</p><button class="btn btn-outline" id="clear-filters">Clear filters</button></div>';
}

async function renderDestinations() {
    const ticket = ++latestRequest;
    const params = new URLSearchParams();
    if (search.value.trim())
        params.set('q', search.value.trim());
    if (type.value)
        params.set('type', type.value);
    if (budget.value)
        params.set('budget', budget.value);

    list.innerHTML = '<p class="muted">Searching…</p>';

    try {
        const data = await GoTripApi.get(`destinations.php?${params.toString()}`);
        if (ticket !== latestRequest)
            return;
        list.innerHTML = data.destinations.length
            ? data.destinations.map(GoTrip.destinationCard).join('')
            : emptyState();
        GoTrip.bindFavorites(list);
        const clearButton = document.getElementById('clear-filters');
        if (clearButton) {
            clearButton.addEventListener('click', () => {
                search.value = '';
                type.value = '';
                budget.value = '';
                renderDestinations();
            });
        }
    }
    catch (error) {
        if (ticket !== latestRequest)
            return;
        list.innerHTML = `<div class="empty-state"><h3>The destinations could not be loaded</h3><p>${error.message}</p></div>`;
    }
}

/* Wait until the typing pauses, then ask the server once. */
search.addEventListener('input', () => {
    clearTimeout(typingTimer);
    typingTimer = setTimeout(renderDestinations, 250);
});
[type, budget].forEach(control => control.addEventListener('change', renderDestinations));

GoTrip.ready.then(() => {
    if (GoTrip.query('type'))
        type.value = GoTrip.query('type');
    if (GoTrip.query('budget'))
        budget.value = GoTrip.query('budget');
    renderDestinations();
});
