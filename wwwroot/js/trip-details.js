/* Display a saved trip and its complete itinerary, loaded from MySQL. */
GoTrip.ready.then(async () => {
    const target = document.getElementById('trip-detail-view');
    const rawId = GoTrip.query('id');

    if (!/^[0-9]+$/.test(rawId || '')) {
        target.innerHTML = '<div class="empty-state"><h2>Trip not found</h2><p>Open a trip from your saved trips.</p><a class="btn btn-primary" href="trip-planner.html">Create a trip</a></div>';
        return;
    }

    let trip;
    try {
        const data = await GoTripApi.get(`trips.php?id=${rawId}`);
        trip = data.trip;
    }
    catch (error) {
        target.innerHTML = `<div class="empty-state"><h2>Trip not found</h2><p>${error.message}</p><a class="btn btn-primary" href="trip-planner.html">Create a trip</a></div>`;
        return;
    }

    render(trip);
});

/* Draw the itinerary and the summary panel, then wire the two actions. */
function render(trip) {
    const target = document.getElementById('trip-detail-view');
    const place = trip.destination;
    const flight = trip.flight;
    const hotel = trip.hotel;
    const findActivity = id => place.activities.find(activity => activity.id === id);

    /* The two lists the change form offers: 2-14 days and 1-6 travellers,
       the same ranges the server accepts. */
    const dayOptions = Array.from({ length: 13 }, (_, index) => index + 2)
        .map(value => `<option value="${value}" ${value === trip.days ? 'selected' : ''}>${value}</option>`)
        .join('');
    const travelerOptions = Array.from({ length: 6 }, (_, index) => index + 1)
        .map(value => `<option value="${value}" ${value === trip.travelers ? 'selected' : ''}>${value}</option>`)
        .join('');

    target.innerHTML = `<a href="favorites.html" class="muted">← Saved places</a><div class="trip-detail-header" style="margin-top:25px"><div><span class="eyebrow">Your personal itinerary</span><h1>${place.name}</h1><p>${trip.date} · ${trip.days} days · ${trip.travelers} travelers</p></div><div class="price">${GoTrip.money(trip.total)}<small>estimated total</small></div></div><div class="planner-layout"><div>${Array.from({ length: trip.days }, (_, i) => {
        const ids = trip.activities[i + 1] || [];
        return `<article class="day-card"><h3>Day ${i + 1}</h3>${ids.length ? ids.map(id => {
            const activity = findActivity(id);
            return activity ? `<div class="selected-activity"><img src="${activity.image}" alt=""><div><strong>${activity.name}</strong><br><small class="muted">${activity.duration} · ${GoTrip.money(activity.price)}</small></div></div>` : '';
        }).join('') : '<p class="muted">Free day — no activities selected.</p>'}</article>`;
    }).join('')}</div><aside class="summary-panel"><span class="eyebrow">Trip overview</span><h3>${place.name}</h3><div class="summary-line"><span>Flight</span><strong>${flight ? flight.airline : 'Not selected'}</strong></div><div class="summary-line"><span>Hotel</span><strong>${hotel ? hotel.name : 'Not selected'}</strong></div><div class="summary-line"><span>Duration</span><strong>${trip.days} days</strong></div><div class="summary-line"><span>Travellers</span><strong>${trip.travelers}</strong></div><form class="trip-edit" id="edit-trip"><h4>Change this trip</h4><label for="edit-days">Days</label><select id="edit-days" name="days">${dayOptions}</select><label for="edit-travelers">Travellers</label><select id="edit-travelers" name="travelers">${travelerOptions}</select><button class="btn btn-gold" type="submit">Save changes</button><p class="muted" id="edit-trip-message" role="status"></p></form><button class="btn btn-outline" style="width:100%;margin-top:20px" id="delete-trip">Delete trip</button></aside></div>`;

    /* Save changes: the server checks the two values again, recalculates the
       total from the database prices and answers with the updated trip. */
    document.getElementById('edit-trip').addEventListener('submit', async (event) => {
        event.preventDefault();
        const button = event.target.querySelector('button[type="submit"]');
        const message = document.getElementById('edit-trip-message');
        button.disabled = true;
        message.textContent = 'Saving…';

        try {
            const result = await GoTripApi.post('trips.php', {
                action: 'update',
                id: trip.id,
                days: document.getElementById('edit-days').value,
                travelers: document.getElementById('edit-travelers').value
            });
            render(result.trip);
            GoTrip.toast('Your trip was updated.');
        }
        catch (error) {
            button.disabled = false;
            message.textContent = Object.values(error.errors || {})[0] || error.message || 'The trip could not be updated.';
        }
    });

    document.getElementById('delete-trip').addEventListener('click', async (event) => {
        if (!confirm('Delete this saved itinerary?'))
            return;
        event.target.disabled = true;
        try {
            await GoTripApi.post('trips.php', { action: 'delete', id: trip.id });
            location.href = 'favorites.html';
        }
        catch (error) {
            event.target.disabled = false;
            GoTrip.toast(error.message || 'The trip could not be deleted.');
        }
    });
}
