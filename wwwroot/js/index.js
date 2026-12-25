/* Home page: featured destinations and quick search, both from the server. */
GoTrip.ready.then(() => {
    const featured = GoTripData.destinations.slice(0, 3);
    document.getElementById('home-destinations').innerHTML = featured.map(GoTrip.destinationCard).join('');
    GoTrip.bindFavorites();
    document.getElementById('destination-options').innerHTML = GoTripData.destinations.map(item => `<option value="${item.name}">`).join('');
    document.getElementById('home-search').addEventListener('submit', event => {
        event.preventDefault();
        const name = document.getElementById('home-destination').value.trim().toLowerCase();
        const style = document.getElementById('home-style').value;
        const budget = document.getElementById('home-budget').value;
        const match = GoTripData.destinations.find(item => item.name.toLowerCase() === name || item.country.toLowerCase() === name);
        const params = new URLSearchParams();
        if (style)
            params.set('type', style);
        if (budget)
            params.set('budget', budget);
        location.href = match ? `pages/destination-details.html?id=${match.id}` : `pages/destinations.html?${params.toString()}`;
    });
});
