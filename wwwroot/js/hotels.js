/*
  Hotel catalogue.
  The destination filter and the sorting happen in MySQL: the page asks
  api/hotels.php and draws whatever comes back.
*/
const hotelDestination = document.getElementById('hotel-destination');
const hotelSort = document.getElementById('hotel-sort');
const hotelList = document.getElementById('hotel-list');

async function renderHotels() {
    const params = new URLSearchParams({ sort: hotelSort.value });
    if (hotelDestination.value)
        params.set('destination', hotelDestination.value);

    hotelList.innerHTML = '<p class="muted">Loading hotels…</p>';

    try {
        const data = await GoTripApi.get(`hotels.php?${params.toString()}`);
        hotelList.innerHTML = data.hotels.length
            ? data.hotels.map((hotel) => `
      <article class="card hotel-card">
        <img src="${hotel.image}" alt="${hotel.name}" loading="lazy">

        <div class="card-body">
          <span class="tag">${hotel.tag}</span>
          <h3>${hotel.name}</h3>
          <p>${hotel.city} · ${'★'.repeat(hotel.stars)} · ${hotel.rating}/5</p>

          <div class="hotel-card-footer">
            <div class="price">
              ${GoTrip.money(hotel.price)}
              <small>per night · demo</small>
            </div>

            <a class="btn btn-outline btn-small" href="hotel-details.html?id=${hotel.id}">
              View hotel
            </a>
          </div>
        </div>
      </article>
    `).join('')
            : '<div class="empty-state">No sample hotels found for this destination.</div>';
    }
    catch (error) {
        hotelList.innerHTML = `<div class="empty-state">The hotels could not be loaded. ${error.message}</div>`;
    }
}

GoTrip.ready.then(() => {
    GoTripData.destinations.forEach((place) => {
        hotelDestination.insertAdjacentHTML('beforeend', `<option value="${place.name}">${place.name}</option>`);
    });

    if (GoTrip.query('destination')) {
        hotelDestination.value = GoTrip.query('destination');
    }

    hotelDestination.addEventListener('change', renderHotels);
    hotelSort.addEventListener('change', renderHotels);

    renderHotels();
});
