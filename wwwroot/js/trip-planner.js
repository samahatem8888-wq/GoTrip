/*
  GO TRIP - TRIP PLANNER

  The planner has four simple steps:
  1. Choose a destination and trip dates.
  2. Compare and select a flight and a hotel.
  3. Add suggested activities to each day.
  4. Review the estimated cost and save the trip.

  The destinations, flights, hotels and activities now come from MySQL through
  api/trip-plan.php. The unsaved draft is still kept in localStorage so a
  refresh does not lose the work; the saved trip goes to the database.

  All prices and travel options in this project are sample data.
*/
const plannerApp = document.getElementById('planner-app');
/* Read the saved draft, or create a new empty draft. */
const trip = GoTrip.get('gotrip-draft-trip', {});
const destinationFromUrl = GoTrip.query('destination');
// A destination selected from the website must override an older saved draft.
if (destinationFromUrl && destinationFromUrl !== trip.destinationId) {
    trip.destinationId = destinationFromUrl;
    trip.flightId = '';
    trip.hotelId = '';
    trip.activities = {};
    trip.stage = 1;
} else {
    trip.destinationId = trip.destinationId || destinationFromUrl || '';
}
trip.days = Number(trip.days) || 4;
trip.date = trip.date || '';
trip.travelers = Number(trip.travelers) || 2;
trip.flightId = trip.flightId || '';
trip.hotelId = trip.hotelId || '';
trip.activities = trip.activities || {};
trip.stage = Number(trip.stage) || 1;

/* The selected destination, with its activities, as the server returned it. */
let place = null;

/* Save the current choices so they remain after refreshing the page. */
function saveDraft() {
    GoTrip.set('gotrip-draft-trip', trip);
}

/* Return the selected destination object. */
function getSelectedDestination() {
    return place;
}

/*
  Ask the server for everything this destination needs: its activities, its
  flights and its hotels. One request, one destination.
*/
async function loadPlace(destinationId) {
    if (!destinationId) {
        place = null;
        GoTripData.flights = [];
        GoTripData.hotels = [];
        return null;
    }

    const bundle = await GoTripApi.get(`trip-plan.php?destination=${encodeURIComponent(destinationId)}`);
    place = bundle.destination;
    GoTripData.flights = bundle.flights;
    GoTripData.hotels = bundle.hotels;
    return place;
}

/*
  Check saved choices against the current catalogue.
  This also safely clears old draft IDs when the catalogue changes.
*/
function validateDraft() {
    if (!place) {
        trip.destinationId = '';
        trip.flightId = '';
        trip.hotelId = '';
        trip.activities = {};
        trip.stage = 1;
        return;
    }

    const savedFlight = GoTrip.flight(trip.flightId);
    if (!savedFlight || savedFlight.to !== place.name) {
        trip.flightId = '';
    }

    const savedHotel = GoTrip.hotel(trip.hotelId);
    if (!savedHotel || savedHotel.city !== place.name) {
        trip.hotelId = '';
    }

    const validActivityIds = place.activities.map((activity) => activity.id);
    Object.keys(trip.activities).forEach((dayNumber) => {
        trip.activities[dayNumber] = (trip.activities[dayNumber] || [])
            .filter((activityId) => validActivityIds.includes(activityId));
    });

    if (trip.stage >= 3 && (!trip.flightId || !trip.hotelId)) {
        trip.stage = 2;
    }
}

/* Create the progress indicator shown at the top of the planner. */
function renderSteps() {
    const labels = [
        '1. Destination',
        '2. Flight & stay',
        '3. Your days',
        '4. Review'
    ];
    return `
    <div class="steps">
      ${labels.map((label, index) => `
        <span class="step ${trip.stage === index + 1 ? 'active' : ''}">
          ${label}
        </span>
      `).join('')}
    </div>
  `;
}

/* STEP 1: Choose a destination, date, trip length and travelers. */
function renderDestinationStep() {
    const selectedPlace = getSelectedDestination();
    plannerApp.innerHTML = `
    ${renderSteps()}

    <section class="planner-step-section">
      <span class="eyebrow">Step 1 · Choose where</span>
      <h2>Where would you like to go?</h2>
      <p>Search for a city or country, then choose your destination.</p>

      <div class="field">
        <label for="place-search">Search destinations</label>
        <input
          id="place-search"
          type="search"
          placeholder="Try Hurghada, Cairo, Paris..."
          value="${selectedPlace ? selectedPlace.name : ''}"
        >
      </div>

      <div class="grid grid-2 destination-options" id="place-options">
        ${GoTripData.destinations.map((option) => `
          <button
            type="button"
            class="destination-suggestion ${option.id === trip.destinationId ? 'selected' : ''}"
            data-place="${option.id}"
          >
            <img src="${option.image}" alt="${option.name}">
            <span>
              <strong>${option.name}</strong>
              <small class="muted">${option.country} · ${option.type}</small>
            </span>
          </button>
        `).join('')}
      </div>

      <div class="form-grid trip-details-fields">
        <div class="field">
          <label for="trip-date">Departure date</label>
          <input
            id="trip-date"
            type="date"
            min="${new Date().toISOString().slice(0, 10)}"
            value="${trip.date}"
          >
        </div>

        <div class="field">
          <label for="trip-days">Number of days</label>
          <select id="trip-days">
            ${[2, 3, 4, 5, 6, 7, 8, 9, 10, 14].map((number) => `
              <option value="${number}" ${trip.days === number ? 'selected' : ''}>
                ${number} days
              </option>
            `).join('')}
          </select>
        </div>

        <div class="field">
          <label for="trip-travelers">Travelers</label>
          <select id="trip-travelers">
            ${[1, 2, 3, 4, 5, 6].map((number) => `
              <option value="${number}" ${trip.travelers === number ? 'selected' : ''}>
                ${number} ${number === 1 ? 'traveler' : 'travelers'}
              </option>
            `).join('')}
          </select>
        </div>
      </div>

      <div class="planner-actions">
        <button class="btn btn-gold" id="to-options" ${!trip.destinationId ? 'disabled' : ''}>
          See flights & hotels ↗
        </button>
      </div>
    </section>
  `;
    const searchInput = document.getElementById('place-search');
    /* Filter the destination cards while the user types. */
    searchInput.addEventListener('input', () => {
        const searchText = searchInput.value.trim().toLowerCase();
        document.querySelectorAll('[data-place]').forEach((button) => {
            const option = GoTrip.destination(button.dataset.place);
            const searchableText = `${option.name} ${option.country} ${option.type}`.toLowerCase();
            button.hidden = !searchableText.includes(searchText);
        });
    });
    /* Save the selected destination and reset old destination-specific choices. */
    document.querySelectorAll('[data-place]').forEach((button) => {
        button.addEventListener('click', async () => {
            button.disabled = true;
            try {
                await loadPlace(button.dataset.place);
            }
            catch (error) {
                button.disabled = false;
                GoTrip.toast(error.message || 'That destination could not be loaded.');
                return;
            }
            trip.destinationId = button.dataset.place;
            trip.flightId = '';
            trip.hotelId = '';
            trip.activities = {};
            trip.stage = 1;
            saveDraft();
            renderPlanner();
        });
    });
    document.getElementById('trip-date').addEventListener('change', (event) => {
        trip.date = event.target.value;
        saveDraft();
    });
    document.getElementById('trip-days').addEventListener('change', (event) => {
        trip.days = Number(event.target.value);
        saveDraft();
    });
    document.getElementById('trip-travelers').addEventListener('change', (event) => {
        trip.travelers = Number(event.target.value);
        saveDraft();
    });
    document.getElementById('to-options').addEventListener('click', () => {
        if (!trip.destinationId) {
            GoTrip.toast('Please choose a destination first.');
            return;
        }
        if (!trip.date) {
            GoTrip.toast('Please choose your departure date.');
            return;
        }
        trip.stage = 2;
        saveDraft();
        renderPlanner();
    });
}

/* Create one selectable card for a flight or hotel. */
function renderOptionCard(item, type, selectedId) {
    const isFlight = type === 'flight';
    const title = isFlight ? item.airline : item.name;
    const image = item.image;
    const priceLabel = isFlight ? 'per traveler' : 'per night';
    const details = isFlight
        ? `${item.code} · ${item.duration} · ${item.stops}`
        : `${'★'.repeat(item.stars)} · Guest rating ${item.rating}/5`;
    const extraDetails = isFlight
        ? `${item.depart} → ${item.arrive}`
        : item.features.join(' · ');
    return `
    <label class="choice-card option-card">
      <img src="${image}" alt="${title}" loading="lazy" onerror="this.onerror=null;this.src='../assets/images/image-fallback.svg'">

      <div class="choice-description">
        ${isFlight ? '' : `<span class="tag">${item.tag}</span>`}
        <h3>${title}</h3>
        <p>${details}</p>
        <p>${extraDetails}</p>
      </div>

      <div class="choice-action">
        <strong class="price">${GoTrip.money(item.price)}</strong>
        <small>${priceLabel} · demo</small>
        <input
          type="radio"
          name="${type}"
          value="${item.id}"
          ${selectedId === item.id ? 'checked' : ''}
          aria-label="Select ${title}"
        >
      </div>
    </label>
  `;
}

/* STEP 2: Show several flights and hotels for the selected destination only. */
function renderTravelOptionsStep() {
    const selectedPlace = getSelectedDestination();
    const flights = GoTripData.flights;
    const hotels = GoTripData.hotels;
    plannerApp.innerHTML = `
    ${renderSteps()}

    <section class="planner-step-section">
      <span class="eyebrow">Step 2 · Compare options</span>
      <h2>Your options for ${selectedPlace.name}.</h2>
      <p>
        Compare ${flights.length} sample flights and ${hotels.length} sample hotels
        for your selected destination.
      </p>

      <h3 class="option-section-title">Choose a flight</h3>
      <div class="option-list">
        ${flights.map((flight) => renderOptionCard(flight, 'flight', trip.flightId)).join('')}
      </div>

      <h3 class="option-section-title">Choose a hotel</h3>
      <div class="option-list">
        ${hotels.map((hotel) => renderOptionCard(hotel, 'hotel', trip.hotelId)).join('')}
      </div>

      <div class="planner-actions planner-actions-between">
        <button class="btn btn-outline" id="back-destination">← Back</button>
        <button class="btn btn-gold" id="to-days">Build my days ↗</button>
      </div>
    </section>
  `;
    document.querySelectorAll('input[name="flight"]').forEach((input) => {
        input.addEventListener('change', () => {
            trip.flightId = input.value;
            saveDraft();
        });
    });
    document.querySelectorAll('input[name="hotel"]').forEach((input) => {
        input.addEventListener('change', () => {
            trip.hotelId = input.value;
            saveDraft();
        });
    });
    document.getElementById('back-destination').addEventListener('click', () => {
        trip.stage = 1;
        renderPlanner();
    });
    document.getElementById('to-days').addEventListener('click', () => {
        if (!trip.flightId || !trip.hotelId) {
            GoTrip.toast('Please select one flight and one hotel first.');
            return;
        }
        trip.stage = 3;
        saveDraft();
        renderPlanner();
    });
}

/* Return true if an activity has already been added to any day. */
function isActivitySelected(activityId) {
    return Object.values(trip.activities).some((dayActivities) => {
        return dayActivities.includes(activityId);
    });
}

/* Create the activity suggestions for one day. */
function renderActivityPicker(selectedPlace, dayNumber) {
    const selectedForDay = trip.activities[dayNumber] || [];
    return selectedPlace.activities.map((activity) => {
        const alreadySelected = isActivitySelected(activity.id);
        const buttonText = alreadySelected
            ? (selectedForDay.includes(activity.id) ? 'Added to this day' : 'Already in another day')
            : `Add to Day ${dayNumber}`;
        return `
      <article class="activity-card">
        <img src="${activity.image}" alt="${activity.name}" loading="lazy" onerror="this.onerror=null;this.src='../assets/images/image-fallback.svg'">

        <div class="card-body">
          <span class="tag">${activity.category}</span>
          <h3>${activity.name}</h3>
          <p>${activity.description}</p>
          <small class="muted">
            ${activity.duration} · ${GoTrip.money(activity.price)}
          </small>

          <button
            class="btn ${alreadySelected ? 'btn-outline' : 'btn-primary'} btn-small"
            data-add-activity="${activity.id}"
            data-day="${dayNumber}"
            ${alreadySelected ? 'disabled' : ''}
          >
            ${buttonText}
          </button>
        </div>
      </article>
    `;
    }).join('');
}

/* Create the selected activities list for one day. */
function renderSelectedActivities(selectedPlace, dayNumber) {
    const selectedIds = trip.activities[dayNumber] || [];
    if (selectedIds.length === 0) {
        return '<p class="muted">No activities selected yet. Open the suggestions to choose places for this day.</p>';
    }
    return selectedIds.map((activityId) => {
        const activity = selectedPlace.activities.find((item) => item.id === activityId);
        if (!activity)
            return '';
        return `
      <div class="selected-activity">
        <img src="${activity.image}" alt="${activity.name}" onerror="this.onerror=null;this.src='../assets/images/image-fallback.svg'">
        <div>
          <strong>${activity.name}</strong>
          <small class="muted">
            ${activity.duration} · ${GoTrip.money(activity.price)}
          </small>
        </div>
        <button
          class="remove"
          data-remove-day="${dayNumber}"
          data-remove-id="${activity.id}"
          aria-label="Remove ${activity.name}"
        >
          ×
        </button>
      </div>
    `;
    }).join('');
}

/* STEP 3: Let the user choose activities and assign them to specific days. */
function renderDaysStep() {
    const selectedPlace = getSelectedDestination();
    const dayCards = Array.from({ length: trip.days }, (_, index) => {
        const dayNumber = index + 1;
        return `
      <article class="day-card">
        <div class="day-title">
          <div>
            <span class="eyebrow">Your itinerary</span>
            <h3>Day ${dayNumber}</h3>
          </div>

          <button class="btn btn-outline btn-small" data-add-day="${dayNumber}">
            + Add activity
          </button>
        </div>

        <div class="selected-activities">
          ${renderSelectedActivities(selectedPlace, dayNumber)}
        </div>

        <div class="activity-picker" id="picker-${dayNumber}" hidden>
          <h4>Suggested experiences in ${selectedPlace.name}</h4>
          <div class="activity-grid">
            ${renderActivityPicker(selectedPlace, dayNumber)}
          </div>
        </div>
      </article>
    `;
    }).join('');
    plannerApp.innerHTML = `
    ${renderSteps()}

    <section class="planner-step-section">
      <span class="eyebrow">Step 3 · Make it yours</span>
      <h2>Plan your days in ${selectedPlace.name}.</h2>
      <p>
        Choose from ${selectedPlace.activities.length} experiences that belong to ${selectedPlace.name}.
        Open a day to see its suggestions. Each experience can be added once to your itinerary.
      </p>

      ${dayCards}

      <div class="planner-actions planner-actions-between">
        <button class="btn btn-outline" id="back-options">← Back</button>
        <button class="btn btn-gold" id="to-review">Review my trip ↗</button>
      </div>
    </section>
  `;
    document.querySelectorAll('[data-add-day]').forEach((button) => {
        button.addEventListener('click', () => {
            const picker = document.getElementById(`picker-${button.dataset.addDay}`);
            picker.hidden = !picker.hidden;
        });
    });
    document.querySelectorAll('[data-add-activity]').forEach((button) => {
        button.addEventListener('click', () => {
            const dayNumber = button.dataset.day;
            const activityId = button.dataset.addActivity;
            if (!trip.activities[dayNumber]) {
                trip.activities[dayNumber] = [];
            }
            if (!isActivitySelected(activityId)) {
                trip.activities[dayNumber].push(activityId);
            }
            saveDraft();
            renderDaysStep();
            /* Keep the selected day's activity suggestions open. */
            document.getElementById(`picker-${dayNumber}`).hidden = false;
        });
    });
    document.querySelectorAll('[data-remove-day]').forEach((button) => {
        button.addEventListener('click', () => {
            const dayNumber = button.dataset.removeDay;
            const activityId = button.dataset.removeId;
            trip.activities[dayNumber] = (trip.activities[dayNumber] || [])
                .filter((id) => id !== activityId);
            saveDraft();
            renderDaysStep();
        });
    });
    document.getElementById('back-options').addEventListener('click', () => {
        trip.stage = 2;
        renderPlanner();
    });
    document.getElementById('to-review').addEventListener('click', () => {
        trip.stage = 4;
        saveDraft();
        renderPlanner();
    });
}

/* Calculate the total using the selected flight, hotel and activities. */
function calculateTripTotal() {
    const flight = GoTrip.flight(trip.flightId);
    const hotel = GoTrip.hotel(trip.hotelId);
    const selectedPlace = getSelectedDestination();
    const flightTotal = flight ? flight.price * trip.travelers : 0;
    const hotelTotal = hotel ? hotel.price * trip.days : 0;
    const activityTotal = Object.values(trip.activities)
        .flat()
        .reduce((total, activityId) => {
        const activity = selectedPlace.activities.find((item) => item.id === activityId);
        return total + (activity ? activity.price : 0);
    }, 0);
    return flightTotal + hotelTotal + activityTotal;
}

/* STEP 4: Review the itinerary, estimated price and save the trip. */
function renderReviewStep() {
    const selectedPlace = getSelectedDestination();
    const flight = GoTrip.flight(trip.flightId);
    const hotel = GoTrip.hotel(trip.hotelId);
    const total = calculateTripTotal();
    const dailyPlan = Array.from({ length: trip.days }, (_, index) => {
        const dayNumber = index + 1;
        const selectedIds = trip.activities[dayNumber] || [];
        const activityNames = selectedIds.map((activityId) => {
            const activity = selectedPlace.activities.find((item) => item.id === activityId);
            return activity ? `<p>✓ ${activity.name}</p>` : '';
        }).join('');
        return `
      <div class="itinerary-day">
        <h3>Day ${dayNumber}</h3>
        ${activityNames || '<p class="muted">Free day — no activities selected.</p>'}
      </div>
    `;
    }).join('');
    const flightTotal = flight ? flight.price * trip.travelers : 0;
    const hotelTotal = hotel ? hotel.price * trip.days : 0;
    const activityTotal = total - flightTotal - hotelTotal;
    plannerApp.innerHTML = `
    ${renderSteps()}

    <div class="planner-layout">
      <section class="planner-step-section">
        <span class="eyebrow">Step 4 · Almost there</span>
        <h2>Your ${selectedPlace.name} escape.</h2>
        <p>${trip.date} · ${trip.days} days · ${trip.travelers} travelers</p>

        <h3>Travel choices</h3>
        <div class="summary-line">
          <span>Flight</span>
          <strong>${flight.airline} · ${GoTrip.money(flight.price)} each</strong>
        </div>
        <div class="summary-line">
          <span>Hotel</span>
          <strong>${hotel.name} · ${GoTrip.money(hotel.price)} / night</strong>
        </div>

        <h3 class="option-section-title">Your day-by-day plan</h3>
        ${dailyPlan}
      </section>

      <aside class="summary-panel">
        <span class="eyebrow">Estimated total</span>
        <h2>${GoTrip.money(total)}</h2>
        <p>Illustrative estimate based on your selected sample options.</p>

        <div class="summary-line">
          <span>Flight total</span>
          <strong>${GoTrip.money(flightTotal)}</strong>
        </div>
        <div class="summary-line">
          <span>Stay total</span>
          <strong>${GoTrip.money(hotelTotal)}</strong>
        </div>
        <div class="summary-line">
          <span>Activities</span>
          <strong>${GoTrip.money(activityTotal)}</strong>
        </div>

        <button class="btn btn-gold summary-button" id="save-trip">
          Save my itinerary ↗
        </button>
        <button class="btn btn-outline summary-button" id="edit-days">
          Edit activities
        </button>
        <p class="muted" style="font-size:.78rem;margin-top:12px">
          ${GoTrip.user
            ? 'This itinerary will be saved to your account in MySQL.'
            : 'This itinerary will be saved for this visit. Log in to keep it in your account.'}
        </p>
      </aside>
    </div>
  `;
    document.getElementById('edit-days').addEventListener('click', () => {
        trip.stage = 3;
        renderPlanner();
    });
    document.getElementById('save-trip').addEventListener('click', async (event) => {
        const button = event.target;
        button.disabled = true;
        button.textContent = 'Saving…';

        try {
            const result = await GoTripApi.post('trips.php', {
                destination_id: trip.destinationId,
                flight_id: trip.flightId,
                hotel_id: trip.hotelId,
                trip_date: trip.date,
                days: trip.days,
                travelers: trip.travelers,
                activities: trip.activities
            });
            GoTrip.set('gotrip-draft-trip', {});
            window.location.href = `trip-details.html?id=${result.id}`;
        }
        catch (error) {
            button.disabled = false;
            button.textContent = 'Save my itinerary ↗';
            const messages = Object.values(error.errors || {});
            GoTrip.toast(messages.length ? messages[0] : (error.message || 'The trip could not be saved.'));
        }
    });
}

/* Display the correct step. */
function renderPlanner() {
    if (!getSelectedDestination()) {
        trip.stage = 1;
    }
    if (trip.stage === 2 && !getSelectedDestination()) {
        trip.stage = 1;
    }
    if (trip.stage === 1) {
        renderDestinationStep();
    }
    else if (trip.stage === 2) {
        renderTravelOptionsStep();
    }
    else if (trip.stage === 3) {
        renderDaysStep();
    }
    else {
        renderReviewStep();
    }
}

/* Load the catalogue and the current destination, then draw the planner. */
GoTrip.ready.then(async () => {
    try {
        await loadPlace(trip.destinationId);
    }
    catch (error) {
        GoTrip.toast(error.message || 'The destination could not be loaded.');
        trip.destinationId = '';
        place = null;
    }
    validateDraft();
    renderPlanner();
});
