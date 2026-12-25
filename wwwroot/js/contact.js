/*
  Contact form.
  The browser checks the fields first, then api/contact.php checks them again
  with the same regular expressions and stores the message in MySQL.
*/
const contactForm = document.getElementById('contact-form');

const contactRules = {
    full_name: /^[\p{L}][\p{L}\p{M}' .-]{2,59}$/u,
    email: /^[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}$/,
    subject: /^[\p{L}\p{N}][\p{L}\p{N}\p{P}\p{S}\p{Zs}]{2,119}$/u,
    message: /^[\p{L}\p{N}][\p{L}\p{N}\p{P}\p{S}\p{Zs}\r\n]{9,1999}$/u
};

const contactMessages = {
    full_name: 'Write 3-60 letters, spaces, apostrophes or hyphens.',
    email: 'Write a valid address such as name@example.com.',
    subject: 'The subject must be 3-120 characters.',
    message: 'The message must be 10-2000 characters.'
};

function checkContactForm(values) {
    const errors = {};
    Object.keys(contactRules).forEach((name) => {
        if (!contactRules[name].test(values[name] || '')) {
            errors[name] = contactMessages[name];
        }
    });
    return errors;
}

contactForm.addEventListener('submit', async (event) => {
    event.preventDefault();
    const values = GoTripForm.collect(contactForm);
    const errors = checkContactForm(values);

    if (Object.keys(errors).length) {
        GoTripForm.setErrors(contactForm, errors);
        GoTripForm.setMessage(contactForm, 'Please check the highlighted fields.');
        return;
    }

    const button = contactForm.querySelector('button[type="submit"]');
    button.disabled = true;

    try {
        const data = await GoTripApi.post('contact.php', values);
        GoTripForm.clear(contactForm);
        GoTripForm.setMessage(contactForm, data.message, 'success');
        contactForm.reset();
        GoTrip.toast('Your message was sent and stored.');
    }
    catch (error) {
        if (error.errors && Object.keys(error.errors).length) {
            GoTripForm.setErrors(contactForm, error.errors);
        }
        GoTripForm.setMessage(contactForm, error.message || 'The message could not be sent.');
    }
    finally {
        button.disabled = false;
    }
});
