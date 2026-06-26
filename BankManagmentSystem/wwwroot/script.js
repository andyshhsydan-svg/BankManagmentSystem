// ===== Tab switching =====
const tabs = document.querySelectorAll('.tab');
const panels = document.querySelectorAll('.panel');

tabs.forEach(tab => {
    tab.addEventListener('click', () => {
        const target = tab.dataset.tab;

        tabs.forEach(t => {
            t.classList.toggle('is-active', t === tab);
            t.setAttribute('aria-selected', t === tab ? 'true' : 'false');
        });

        panels.forEach(p => {
            p.classList.toggle('is-active', p.dataset.panel === target);
        });
    });
});

// ===== Account type picker =====
const typeCards = document.querySelectorAll('.type-card');
const accountTypeInput = document.getElementById('accountType');

typeCards.forEach(card => {
    card.addEventListener('click', () => {
        typeCards.forEach(c => c.classList.remove('is-active'));
        card.classList.add('is-active');
        accountTypeInput.value = card.dataset.value;
    });
});

// ===== Helpers =====
function setNote(el, message, type) {
    el.textContent = message;
    el.classList.remove('is-error', 'is-success');
    if (type) el.classList.add(type);
}

function setLoading(button, isLoading, label) {
    button.disabled = isLoading;
    button.querySelector('span').textContent = isLoading ? 'در حال ارسال...' : label;
}

// ===== Login form =====
const loginForm = document.getElementById('loginForm');
const loginNote = document.getElementById('loginNote');

loginForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    setNote(loginNote, '', null);

    const email = document.getElementById('loginEmail').value.trim();
    const password = document.getElementById('loginPassword').value;

    if (!email || !password) {
        setNote(loginNote, 'ایمیل و رمز عبور را وارد کنید.', 'is-error');
        return;
    }

    const button = loginForm.querySelector('.btn-primary');
    setLoading(button, true, 'ورود به حساب');

    try {
        const res = await fetch('/api/accounts/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password })
        });

        if (!res.ok) {
            const err = await res.json().catch(() => ({}));
            throw new Error(err.message || 'ایمیل یا رمز عبور اشتباه است.');
        }

        const data = await res.json();
        setNote(loginNote, 'ورود موفق.', 'is-success');
        sessionStorage.setItem('currentUser', JSON.stringify(data));
        window.location.href = '/Dashboard';

    } catch (err) {
        setNote(loginNote, err.message, 'is-error');
    } finally {
        setLoading(button, false, 'ورود به حساب');
    }
});

// ===== Signup form =====
const signupForm = document.getElementById('signupForm');
const signupNote = document.getElementById('signupNote');
const resultModal = document.getElementById('resultModal');

signupForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    setNote(signupNote, '', null);

    const payload = {
        firstName: document.getElementById('firstName').value.trim(),
        lastName: document.getElementById('lastName').value.trim(),
        email: document.getElementById('signupEmail').value.trim(),
        budget: Number(document.getElementById('initialBudget').value),
        accountType: accountTypeInput.value
    };

    if (!payload.firstName || !payload.lastName || !payload.email) {
        setNote(signupNote, 'همه فیلدها را پر کنید.', 'is-error');
        return;
    }

    if (!payload.budget || payload.budget <= 0) {
        setNote(signupNote, 'مبلغ اولیه باید بزرگتر از صفر باشد.', 'is-error');
        return;
    }

    const button = signupForm.querySelector('.btn-primary');
    setLoading(button, true, 'افتتاح حساب');

    try {
        const res = await fetch('/api/accounts', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (!res.ok) {
            const err = await res.json().catch(() => ({}));
            throw new Error(err.message || 'افتتاح حساب با خطا مواجه شد.');
        }

        const data = await res.json();

        document.getElementById('resultPassword').textContent = data.password || '—';
        document.getElementById('resultAccountId').textContent = data.accountId || '—';
        resultModal.classList.add('is-active');

        signupForm.reset();
        typeCards.forEach(c => c.classList.remove('is-active'));
        typeCards[0].classList.add('is-active');
        accountTypeInput.value = 'Deposit';

    } catch (err) {
        setNote(signupNote, err.message, 'is-error');
    } finally {
        setLoading(button, false, 'افتتاح حساب');
    }
});

// ===== Modal close =====
document.getElementById('modalClose').addEventListener('click', () => {
    resultModal.classList.remove('is-active');
});

resultModal.addEventListener('click', (e) => {
    if (e.target === resultModal) {
        resultModal.classList.remove('is-active');
    }
});