/*
  Login and registration.
  The same rules run twice: here for an instant answer, and in PHP because the
  browser cannot be trusted. The PHP answer always wins.
*/
const authRules = {
    full_name: /^[\p{L}][\p{L}\p{M}' .-]{2,59}$/u,
    email: /^[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}$/,
    phone: /^\+?[0-9]{8,15}$/,
    password: /^(?=.*[A-Za-z])(?=.*[0-9])\S{8,72}$/
};

const authMessages = {
    full_name: 'Use 3-60 letters, spaces, apostrophes or hyphens.',
    email: 'Write a valid address such as name@example.com.',
    phone: 'Use 8-15 digits, with an optional + at the start.',
    password: 'At least 8 characters, with one letter and one number, and no spaces.',
    password_confirm: 'The two passwords do not match.'
};

function checkAuthForm(form) {
    const values = GoTripForm.collect(form);
    const errors = {};

    Object.keys(authRules).forEach((name) => {
        const input = form.querySelector(`[name="${name}"]`);
        if (!input) {
            return;
        }
        if (input.value === '' && input.required) {
            errors[name] = 'This field is required.';
        }
        else if (input.value !== '' && !authRules[name].test(input.value)) {
            errors[name] = authMessages[name];
        }
    });

    const password = form.querySelector('[name="password"]');
    const confirm = form.querySelector('[name="password_confirm"]');
    if (confirm && password && confirm.value !== password.value) {
        errors.password_confirm = authMessages.password_confirm;
    }

    return errors;
}

function startAuthForm(form, endpoint) {
    if (!form) {
        return;
    }

    form.addEventListener('submit', async (event) => {
        event.preventDefault();
        const errors = checkAuthForm(form);

        if (Object.keys(errors).length) {
            GoTripForm.setErrors(form, errors);
            GoTripForm.setMessage(form, 'Please check the highlighted fields.');
            return;
        }

        const button = form.querySelector('button[type="submit"]');
        button.disabled = true;
        GoTripForm.setMessage(form, 'Sending…', 'success');

        try {
            const data = await GoTripApi.post(endpoint, GoTripForm.collect(form));
            GoTripForm.setMessage(form, data.message, 'success');
            const next = GoTrip.query('next') || 'favorites.html';
            setTimeout(() => { location.href = next; }, 700);
        }
        catch (error) {
            if (error.errors && Object.keys(error.errors).length) {
                GoTripForm.setErrors(form, error.errors);
            }
            GoTripForm.setMessage(form, error.message || 'Something went wrong. Please try again.');
            button.disabled = false;
        }
    });
}

startAuthForm(document.getElementById('login-form'), 'auth/login.php');
startAuthForm(document.getElementById('register-form'), 'auth/register.php');
