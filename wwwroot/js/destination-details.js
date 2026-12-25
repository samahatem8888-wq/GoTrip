/* Destination details and the entry point to the trip planner. */
GoTrip.ready.then(async () => {
    const target = document.getElementById('destination-detail');
    const id = GoTrip.query('id');

    if (!id) {
        return;
    }

    target.innerHTML = '<p class="muted">Loading destination…</p>';

    try {
        const data = await GoTripApi.get(`destination.php?id=${encodeURIComponent(id)}`);
        const item = data.destination;
        target.innerHTML = `<a href="destinations.html" class="muted">← All destinations</a><div style="margin:22px 0"><img class="destination-cover" src="${item.image}" alt="${item.name}"></div><span class="eyebrow">${item.country} · ${item.type}</span><h1>${item.name}</h1><p style="max-width:700px">${item.description}</p><div class="highlight-list" style="margin:24px 0">${item.highlights.map(value => `<span>${value}</span>`).join('')}</div><div class="grid grid-2" style="align-items:center;margin-top:30px"><div><h3>Estimated daily budget</h3><p>${GoTrip.money(item.dailyBudget)} per person, as a planning estimate.</p></div><div style="text-align:right"><a class="btn btn-gold" href="trip-planner.html?destination=${item.id}">Plan a trip here ↗</a></div></div><section class="section" style="padding-bottom:0"><div class="section-heading"><span class="eyebrow">Ideas for your stay</span><h2>Things to do in ${item.name}.</h2></div><div class="activity-grid">${item.activities.map(activity => `<article class="activity-card"><img src="${activity.image}" alt="${activity.name}"><div class="card-body"><span class="tag">${activity.category}</span><h3>${activity.name}</h3><p>${activity.description}</p></div></article>`).join('')}</div></section>`;
    }
    catch (error) {
        target.innerHTML = `<div class="empty-state"><h2>Destination not found</h2><p>${error.message}</p><a class="btn btn-primary" href="destinations.html">Browse destinations</a></div>`;
    }
});
