const form = document.querySelector('#registration-form');
const result = document.querySelector('#result');
const submitButton = form.querySelector('button');

form.addEventListener('submit', async event => {
    event.preventDefault();
    if (!form.reportValidity()) return;
    submitButton.disabled = true;
    result.className = 'mt-3 mb-0';
    result.textContent = 'Creating your account…';
    const data = Object.fromEntries(new FormData(form));
    try {
        const response = await fetch('/api/registrations', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
        const body = await response.json();
        if (!response.ok) {
            const errors = body.errors ? Object.values(body.errors).flat().join(' ') : body.title;
            throw new Error(errors || 'Registration failed.');
        }
        result.textContent = 'Account created successfully, ' + body.name + '!';
        form.reset();
    } catch (error) {
        result.classList.add('error');
        result.textContent = error.message || 'Unable to connect. Try again.';
    } finally {
        submitButton.disabled = false;
    }
});
