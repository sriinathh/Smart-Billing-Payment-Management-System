// --- Initialization & Auth Check ---
// Auth removed for public UI: dashboard scripts will avoid auto-redirects
const getCookie = (name) => document.cookie.split('; ').find(row => row.startsWith(name + '='))?.split('=')[1];
let user = null;
try { user = JSON.parse(localStorage.getItem('user')); } catch (e) { user = null; }

document.addEventListener('DOMContentLoaded', () => {
    document.body.style.opacity = '1';
    initApp();
});

function initApp() {
    document.getElementById('welcome-text').innerText = `Hello, ${user?.fullName || 'User'}`;
    document.getElementById('user-role-badge').innerText = (user && user.role === 'Admin') ? 'Administrator Priority Account' : 'Standard User Account';

    if (user && user.role === 'Admin') {
        document.getElementById('nav-admin').classList.remove('hidden');
        document.getElementById('nav-user').classList.remove('hidden'); // Admins can also see user view
        document.getElementById('admin-create-btn').style.display = 'block';
        showSection('admin-dashboard');
    } else {
        document.getElementById('nav-user').classList.remove('hidden');
        showSection('user-dashboard');
    }

    // Bind profile events (if available)
    if (user) {
        const nameEl = document.getElementById('profile-name');
        const emailEl = document.getElementById('profile-email');
        if (nameEl) nameEl.value = user.fullName;
        if (emailEl) emailEl.value = user.email;
    }
}

// --- Navigation ---
function showSection(sectionId) {
    // Hide all sections
    document.querySelectorAll('.section').forEach(s => s.classList.add('hidden'));

    // Remove active class from nav
    document.querySelectorAll('.nav-link').forEach(l => l.classList.remove('active'));

    // Show target section
    const section = document.getElementById(`${sectionId}-section`);
    if (section) section.classList.remove('hidden');

    // Load data based on section
    switch (sectionId) {
        case 'user-dashboard': loadUserDashboard(); break;
        case 'my-bills': loadMyBills(); break;
        case 'payment-history': loadPaymentHistory(); break;
        case 'admin-dashboard': loadAdminDashboard(); break;
        case 'admin-audit': loadAuditLogs(); break;
        case 'admin-reports': loadAdminReports(); break;
    }
}

// --- Data Loading: User ---

async function loadUserDashboard() {
    try {
        const stats = await api.get('/user/dashboard');
        document.getElementById('stat-total-bills').innerText = stats.pendingBillsCount + stats.paidBillsCount;
        document.getElementById('stat-pending-amt').innerText = `$${stats.totalPendingAmount.toFixed(2)}`;
        document.getElementById('stat-total-paid').innerText = `$${stats.totalPaidAmount.toFixed(2)}`;
    } catch (err) { console.error('Dashboard Load Error:', err); }
}

async function loadMyBills() {
    try {
        const bills = await api.get('/user/my-bills');
        const body = document.getElementById('my-bills-body');
        body.innerHTML = bills.length ? bills.map(b => `
            <tr class="animate-fade">
                <td>#${b.billId}</td>
                <td style="font-weight:600; color: #1e293b;">$${b.amount.toFixed(2)}</td>
                <td>${new Date(b.dueDate).toLocaleDateString()}</td>
                <td><span class="badge badge-${b.status.toLowerCase()}">${b.status}</span></td>
                <td>
                    ${b.status === 'Pending' || b.status === 'Overdue'
                ? `<button class="btn btn-primary btn-sm" onclick="payBill(${b.billId}, ${b.amount})">Pay Now</button>`
                : '<span style="color:var(--success)">✓ Completed</span>'}
                </td>
            </tr>
        `).join('') : '<tr><td colspan="5" style="text-align:center;">No bills found.</td></tr>';
    } catch (err) { console.error(err); }
}

async function loadPaymentHistory() {
    try {
        const history = await api.get('/user/payment-history');
        const body = document.getElementById('history-body');
        body.innerHTML = history.length ? history.map(h => `
            <tr>
                <td style="font-size: 0.75rem; font-family: monospace;">${h.transactionId}</td>
                <td style="font-weight:600;">$${h.amountPaid.toFixed(2)}</td>
                <td>${new Date(h.paymentDate).toLocaleDateString()}</td>
                <td><span class="badge badge-success">${h.status}</span></td>
                <td><button class="btn btn-outline btn-sm" onclick="downloadReceipt('${h.transactionId}')">PDF</button></td>
            </tr>
        `).join('') : '<tr><td colspan="5" style="text-align:center;">No transactions yet.</td></tr>';
    } catch (err) { console.error(err); }
}

// --- Data Loading: Admin ---

async function loadAdminDashboard() {
    try {
        const stats = await api.get('/admin/dashboard');
        document.getElementById('admin-stat-users').innerText = stats.totalUsers;
        document.getElementById('admin-stat-revenue').innerText = `$${stats.totalRevenue.toFixed(2)}`;
        document.getElementById('admin-stat-bills').innerText = stats.totalBillsIssued;
    } catch (err) { console.error(err); }
}

async function loadAuditLogs() {
    try {
        const logs = await api.get('/admin/audit-logs');
        const body = document.getElementById('audit-body');
        body.innerHTML = logs.map(l => `
            <tr>
                <td>${l.logId}</td>
                <td>${new Date(l.timestamp).toLocaleString()}</td>
                <td style="font-weight:600;">${l.action}</td>
                <td>${l.ipAddress}</td>
                <td>User #${l.userId || 'System'}</td>
            </tr>
        `).join('');
    } catch (err) { console.error(err); }
}

async function loadAdminReports() {
    try {
        const reports = await api.get('/admin/payment-report');
        const container = document.getElementById('reports-container');
        container.innerHTML = `
            <table>
                <thead>
                    <tr>
                        <th>TXN ID</th>
                        <th>Bill ID</th>
                        <th>Amount</th>
                        <th>Date</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    ${reports.map(r => `
                        <tr>
                            <td>${r.transactionId}</td>
                            <td>#${r.billId}</td>
                            <td>$${r.amountPaid.toFixed(2)}</td>
                            <td>${new Date(r.paymentDate).toLocaleDateString()}</td>
                            <td>${r.status}</td>
                        </tr>
                    `).join('')}
                </tbody>
            </table>
        `;
    } catch (err) { console.error(err); }
}

// --- Action Functions ---

async function payBill(billId, amount) {
    const transactionId = 'PAY-' + crypto.randomUUID().split('-')[0].toUpperCase();
    if (!confirm(`Confirm payment of $${amount.toFixed(2)} for Invoice #${billId}?`)) return;

    try {
        const btn = event.target;
        btn.disabled = true;
        btn.innerText = 'Processing...';

        await api.post('/user/pay-bill', { billId, amount, transactionId });

        // Show success and refresh
        alert('Payment processed successfully! Your balance has been updated.');
        loadMyBills();
        loadUserDashboard();
    } catch (err) {
        alert('Payment Failed: ' + err.message);
        event.target.disabled = false;
        event.target.innerText = 'Pay Now';
    }
}

document.getElementById('create-bill-form')?.addEventListener('submit', async (e) => {
    e.preventDefault();
    const userId = parseInt(document.getElementById('bill-userId').value);
    const amount = parseFloat(document.getElementById('bill-amount').value);
    const dueDate = document.getElementById('bill-date').value;

    try {
        await api.post('/admin/create-bill', { userId, amount, dueDate });
        alert('Invoice generated successfully.');
        showSection('admin-dashboard');
    } catch (err) { alert(err.message); }
});

document.getElementById('profile-form')?.addEventListener('submit', async (e) => {
    e.preventDefault();
    const fullName = document.getElementById('profile-name').value;
    try {
        const result = await api.put('/user/update-profile', { fullName });
        localStorage.setItem('user', JSON.stringify({ ...user, fullName: result.fullName, token: result.token }));
        alert('Profile updated successfully.');
        location.reload();
    } catch (err) { alert(err.message); }
});

async function exportReports() {
    try {
        const auth = getAuthToken();
        const response = await fetch('/api/v1/admin/export-payments', {
            headers: { 'Authorization': auth ? `Bearer ${auth}` : '' }
        });
        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `RevenueReport_${new Date().toISOString().split('T')[0]}.csv`;
        document.body.appendChild(a);
        a.click();
        a.remove();
    } catch (err) { alert('Export failed'); }
}

function downloadReceipt(txnId) {
    alert(`Generating PDF Receipt for ${txnId}...\n(PDF Service integration placeholder)`);
}

async function logout() {
    if (!confirm('Are you sure you want to log out?')) return;
    try {
        // No server-side logout endpoint in public UI
    } catch (e) { console.warn('Logout request failed', e); }
    localStorage.clear();
    window.location.href = '/';
}
