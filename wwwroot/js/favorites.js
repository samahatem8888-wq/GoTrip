/*
  Saved places and saved trips.
  Both lists come from MySQL through api/favorites.php and api/trips.php.
  A visitor who is not logged in still gets the same two lists: the server
  keeps them in the PHP session until they log in.
*/
GoTrip.ready.then(async () => {
    const placesTarget = document.getElementById('favorites-list');
    const tripsTarget = document.getElementById('saved-trips');

    try {
        const favorites = await GoTripApi.get('favorites.php');
        GoTrip.favorites = new Set(favorites.ids);
        placesTarget.innerHTML = favorites.destinations.length
            ? favorites.destinations.map(GoTrip.destinationCard).join('')
            : '<div class="empty-state"><h2>No saved places yet.</h2><p>Save destinations you like and they will appear here.</p><a class="btn btn-primary" href="destinations.html">Explore destinations</a></div>';
        GoTrip.bindFavorites(placesTarget);
    }
    catch (error) {
        placesTarget.innerHTML = `<div class="empty-state"><h2>Saved places could not be loaded</h2><p>${error.message}</p></div>`;
    }

    try {
        const data = await GoTripApi.get('trips.php');
        if (!tripsTarget)
            return;
        tripsTarget.innerHTML = data.trips.length
            ? data.trips.map(trip => `
      <article class="card hotel-card">
        <img src="${trip.destination.image}" alt="${trip.destination.name}" loading="lazy">
        <div class="card-body">
          <span class="tag">${trip.days} days · ${trip.travelers} ${trip.travelers === 1 ? 'traveler' : 'travelers'}</span>
          <h3>${trip.destination.name}</h3>
          <p>${trip.date} · ${trip.flight ? trip.flight.airline : 'no flight'} · ${trip.hotel ? trip.hotel.name : 'no hotel'}</p>
          <div class="hotel-card-footer">
            <div class="price">${GoTrip.money(trip.total)}<small>estimated total</small></div>
            <a class="btn btn-outline btn-small" href="trip-details.html?id=${trip.id}">Open trip</a>
          </div>
        </div>
      </article>
    `).join('')
            : '<div class="empty-state"><h2>No saved trips yet.</h2><p>Build an itinerary in the trip planner and save it.</p><a class="btn btn-primary" href="trip-planner.html">Plan a trip</a></div>';
    }
    catch (error) {
        if (tripsTarget) {
            tripsTarget.innerHTML = `<div class="empty-state"><h2>Saved trips could not be loaded</h2><p>${error.message}</p></div>`;
        }
    }
});
