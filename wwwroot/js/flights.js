/*
  Flight catalogue.
  The destination filter and the sorting happen in MySQL: the page asks
  api/flights.php and draws whatever comes back.
*/
const destinationSelect = document.getElementById('flight-destination');
const sortSelect = document.getElementById('flight-sort');
const flightList = document.getElementById('flight-list');

async function renderFlights() {
    const params = new URLSearchParams({ sort: sortSelect.value });
    if (destinationSelect.value)
        params.set('destination', destinationSelect.value);

    flightList.innerHTML = '<p class="muted">Loading flights…</p>';

    try {
        const data = await GoTripApi.get(`flights.php?${params.toString()}`);
        flightList.innerHTML = data.flights.length
            ? data.flights.map((flight) => {
                const place = GoTrip.destinationByName(flight.to);
                return `
      <article class="choice-card">
        <img src="${flight.image}" alt="${flight.airline} flight" loading="lazy">

        <div>
          <span class="tag">${flight.stops}</span>
          <h3>${flight.airline}</h3>
          <p>${flight.code} · ${flight.duration}</p>

          <div class="flight-route">
            <span class="flight-time">
              ${flight.depart}
              <small class="muted">${flight.from}</small>
            </span>
            <span class="flight-line"></span>
            <span class="flight-time">
              ${flight.arrive}
              <small class="muted">${flight.to}</small>
            </span>
          </div>
        </div>

        <div class="choice-action">
          <strong class="price">${GoTrip.money(flight.price)}</strong>
          <small>per traveler · demo</small>
          ${place ? `<a class="btn btn-outline btn-small" href="trip-planner.html?destination=${place.id}">Plan this trip</a>` : ''}
        </div>
      </article>
    `;
            }).join('')
            : '<div class="empty-state">No sample flights found for this destination.</div>';
    }
    catch (error) {
        flightList.innerHTML = `<div class="empty-state">The flights could not be loaded. ${error.message}</div>`;
    }
}

GoTrip.ready.then(() => {
    GoTripData.destinations.forEach((place) => {
        destinationSelect.insertAdjacentHTML('beforeend', `<option value="${place.name}">${place.name}</option>`);
    });

    if (GoTrip.query('destination')) {
        destinationSelect.value = GoTrip.query('destination');
    }

    destinationSelect.addEventListener('change', renderFlights);
    sortSelect.addEventListener('change', renderFlights);

    renderFlights();
});
