/* Shared form helpers: collect values and show the server's field errors. */
const GoTripForm = {
    collect(form) {
        const data = {};
        new FormData(form).forEach((value, key) => {
            data[key] = String(value).trim();
        });
        return data;
    },
    clear(form) {
        form.querySelectorAll('[data-error-for]').forEach(span => {
            span.textContent = '';
        });
        form.querySelectorAll('.field.has-error').forEach(field => field.classList.remove('has-error'));
        const message = form.querySelector('.form-message');
        if (message) {
            message.className = 'form-message';
            message.textContent = '';
        }
    },
    setErrors(form, errors) {
        GoTripForm.clear(form);
        Object.entries(errors || {}).forEach(([name, text]) => {
            const span = form.querySelector(`[data-error-for="${name}"]`);
            if (!span) {
                return;
            }
            span.textContent = text;
            const field = span.closest('.field');
            if (field) {
                field.classList.add('has-error');
            }
        });
        const first = form.querySelector('.field.has-error input, .field.has-error textarea');
        if (first) {
            first.focus();
        }
    },
    setMessage(form, text, type = 'error') {
        const box = form.querySelector('.form-message');
        if (!box) {
            return;
        }
        box.textContent = text;
        box.className = `form-message show ${type}`;
    }
};
