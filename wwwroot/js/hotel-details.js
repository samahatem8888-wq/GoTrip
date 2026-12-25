/* Individual sample hotel information. */
GoTrip.ready.then(async () => {
    const target = document.getElementById('hotel-detail');
    const id = GoTrip.query('id');

    if (!id) {
        return;
    }

    try {
        const data = await GoTripApi.get(`hotel.php?id=${encodeURIComponent(id)}`);
        const hotel = data.hotel;
        target.innerHTML = `<a href="hotels.html" class="muted">← All hotels</a><img class="hotel-detail-image" style="margin:22px 0" src="${hotel.image}" alt="${hotel.name}"><span class="eyebrow">${hotel.city} · ${hotel.tag}</span><h1>${hotel.name}</h1><p>Guest rating ${hotel.rating}/5 · ${'★'.repeat(hotel.stars)}</p><div class="grid grid-2"><div><h3>What this stay offers</h3><div class="highlight-list">${hotel.features.map(feature => `<span>${feature}</span>`).join('')}</div></div><div class="card card-body"><span class="muted">Estimated price per night</span><div class="price">${GoTrip.money(hotel.price)}</div><p>Illustrative price for the project demo.</p><button class="btn btn-gold" id="select-hotel">Select this hotel</button></div></div>`;

        const button = document.getElementById('select-hotel');
        if (button) {
            button.addEventListener('click', () => {
                GoTrip.set('gotrip-selected-hotel', hotel.id);
                GoTrip.toast('Hotel selected. Continue in Trip Planner.');
            });
        }
    }
    catch (error) {
        target.innerHTML = `<div class="empty-state"><h2>Hotel not found</h2><p>${error.message}</p><a class="btn btn-primary" href="hotels.html">Browse hotels</a></div>`;
    }
});
