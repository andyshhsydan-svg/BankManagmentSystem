// ===== اطلاعات کاربر از sessionStorage =====
const currentUser = JSON.parse(sessionStorage.getItem('currentUser') || 'null');

if (!currentUser) {
    window.location.href = '/';
}

document.getElementById('userName').textContent = currentUser.fullName || currentUser.name;
document.getElementById('userEmail').textContent = currentUser.email || '';

// ===== خروج =====
document.getElementById('logoutBtn').addEventListener('click', () => {
    sessionStorage.removeItem('currentUser');
    window.location.href = '/';
});

// ===== بارگذاری حساب‌ها =====
let selectedAccountId = null;

async function loadAccounts() {
    const res = await fetch(`/api/accounts/person/${currentUser.personId}`);
    const accounts = await res.json();

    const container = document.getElementById('accountsList');

    if (!accounts || accounts.length === 0) {
        container.innerHTML = '<p style="color: var(--ledger); font-size: 0.9rem;">هیچ حسابی یافت نشد.</p>';
        return;
    }

    container.innerHTML = accounts.map(acc => `
        <div class="account-card" data-id="${acc.id}" onclick="selectAccount('${acc.id}', '${acc.type}', ${acc.budget})">
            <div>
                <div style="font-weight: 600">${acc.type}</div>
                <div class="account-id">${acc.id}</div>
            </div>
            <div class="account-balance">${acc.budget.toLocaleString('fa-IR')} تومان</div>
        </div>
    `).join('');
}

loadAccounts();

// ===== انتخاب حساب =====
function selectAccount(id, type, budget) {
    selectedAccountId = id;

    document.querySelectorAll('.account-card').forEach(c => c.classList.remove('selected'));
    document.querySelector(`.account-card[data-id="${id}"]`).classList.add('selected');

    document.getElementById('selectedAccountLabel').textContent = `${type} — ${id.slice(0, 8)}...`;
    document.getElementById('opsSection').style.display = 'block';
    document.getElementById('selectNote').style.display = 'none';
}

// ===== تب‌های عملیات =====
const opsTabs = document.querySelectorAll('.ops-tab');
const opsPanels = document.querySelectorAll('.ops-panel');

opsTabs.forEach(tab => {
    tab.addEventListener('click', () => {
        const target = tab.dataset.ops;
        opsTabs.forEach(t => t.classList.toggle('is-active', t === tab));
        opsPanels.forEach(p => p.classList.toggle('is-active', p.dataset.opsPanel === target));
    });
});

// ===== Helper =====
function setNote(id, msg, type) {
    const el = document.getElementById(id);
    el.textContent = msg;
    el.className = 'form-note ' + (type || '');
}

// ===== واریز =====
document.getElementById('depositBtn').addEventListener('click', async () => {
    if (!selectedAccountId) return;
    const amount = Number(document.getElementById('depositAmount').value);
    if (!amount || amount <= 0) { setNote('depositNote', 'مبلغ معتبر وارد کنید.', 'is-error'); return; }

    const res = await fetch(`/api/accounts/${selectedAccountId}/deposit`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ amount })
    });
    const data = await res.json();
    if (res.ok) {
        setNote('depositNote', 'واریز موفق!', 'is-success');
        loadAccounts();
    } else {
        setNote('depositNote', data.message || 'خطا', 'is-error');
    }
});

// ===== برداشت =====
document.getElementById('withdrawBtn').addEventListener('click', async () => {
    if (!selectedAccountId) return;
    const amount = Number(document.getElementById('withdrawAmount').value);
    if (!amount || amount <= 0) { setNote('withdrawNote', 'مبلغ معتبر وارد کنید.', 'is-error'); return; }

    const res = await fetch(`/api/accounts/${selectedAccountId}/withdraw`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ amount })
    });
    const data = await res.json();
    if (res.ok) {
        setNote('withdrawNote', 'برداشت موفق!', 'is-success');
        loadAccounts();
    } else {
        setNote('withdrawNote', data.message || 'خطا', 'is-error');
    }
});

// ===== انتقال =====
document.getElementById('transferBtn').addEventListener('click', async () => {
    if (!selectedAccountId) return;
    const destId = document.getElementById('destAccountId').value.trim();
    const amount = Number(document.getElementById('transferAmount').value);

    if (!destId) { setNote('transferNote', 'شناسه حساب مقصد را وارد کنید.', 'is-error'); return; }
    if (!amount || amount <= 0) { setNote('transferNote', 'مبلغ معتبر وارد کنید.', 'is-error'); return; }

    const res = await fetch('/api/accounts/transfer', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ sourceId: selectedAccountId, destinationId: destId, amount })
    });
    const data = await res.json();
    if (res.ok) {
        setNote('transferNote', 'انتقال موفق!', 'is-success');
        loadAccounts();
    } else {
        setNote('transferNote', data.message || 'خطا', 'is-error');
    }
});

// ===== تاریخچه =====
document.getElementById('historyBtn').addEventListener('click', async () => {
    if (!selectedAccountId) return;

    const res = await fetch(`/api/accounts/${selectedAccountId}/transactions`);
    const data = await res.json();

    const container = document.getElementById('historyContainer');

    if (!data || data.length === 0) {
        container.innerHTML = '<p style="color:var(--ledger);font-size:0.85rem;margin-top:0.5rem">تراکنشی یافت نشد.</p>';
        return;
    }

    const typeLabel = { 'Deposit': 'واریز', 'Withdrawal': 'برداشت', 'Transfer': 'انتقال' };
    const typeClass = { 'Deposit': 'badge-deposit', 'Withdrawal': 'badge-withdrawal', 'Transfer': 'badge-transfer' };

    container.innerHTML = `
        <table class="history-table">
            <thead>
                <tr>
                    <th>تاریخ</th>
                    <th>نوع</th>
                    <th>مبلغ</th>
                    <th>موجودی بعد</th>
                </tr>
            </thead>
            <tbody>
                ${data.map(t => `
                    <tr>
                        <td>${new Date(t.date).toLocaleDateString('fa-IR')}</td>
                        <td class="${typeClass[t.type] || ''}">${typeLabel[t.type] || t.type}</td>
                        <td>${t.amount.toLocaleString('fa-IR')} تومان</td>
                        <td>${t.balanceAfter.toLocaleString('fa-IR')} تومان</td>
                    </tr>
                `).join('')}
            </tbody>
        </table>
    `;
});