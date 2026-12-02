(() => {
  const API = '/api/tickets';
  const $ = (id) => document.getElementById(id);
  const rows = $('ticket-rows'), table = $('ticket-table'), loading = $('state-loading'),
        empty = $('state-empty'), errorBox = $('state-error'), errorMsg = $('state-error-msg'),
        alertBox = $('action-alert'), search = $('search'), statusFilter = $('status-filter');

  const STATUSES = [['Open', 'Open'], ['InProgress', 'In Progress'], ['Closed', 'Closed']];
  const PRIORITY_CLASS = { High: 'bg-danger', Medium: 'bg-warning text-dark', Low: 'bg-success' };

  let controller = null, debounceTimer = null;

  function show(state) {
    loading.hidden = state !== 'loading';
    empty.hidden = state !== 'empty';
    errorBox.hidden = state !== 'error';
    table.hidden = state !== 'table';
  }

  function flash(message, type) {
    alertBox.innerHTML = '';
    const div = document.createElement('div');
    div.className = `alert alert-${type} py-2`;
    div.textContent = message;
    alertBox.appendChild(div);
    setTimeout(() => div.remove(), 4000);
  }

  async function load() {
    if (controller) controller.abort(); // ignore stale responses
    controller = new AbortController();
    show('loading');
    const params = new URLSearchParams();
    if (statusFilter.value) params.set('status', statusFilter.value);
    if (search.value.trim()) params.set('search', search.value.trim());
    try {
      const res = await fetch(`${API}?${params}`, { signal: controller.signal, headers: { Accept: 'application/json' } });
      if (!res.ok) throw new Error(`Server returned ${res.status}.`);
      render(await res.json());
    } catch (e) {
      if (e.name === 'AbortError') return;
      errorMsg.textContent = `Could not load tickets. ${e.message}`;
      show('error');
    }
  }

  function render(items) {
    rows.innerHTML = '';
    if (!items.length) return show('empty');
    for (const t of items) rows.appendChild(buildRow(t));
    show('table');
  }

  function buildRow(t) {
    const tr = document.createElement('tr');

    const titleTd = document.createElement('td');
    const a = document.createElement('a');
    a.href = `/Tickets/Details/${t.id}`;
    a.textContent = t.title;
    titleTd.appendChild(a);

    const prioTd = document.createElement('td');
    const badge = document.createElement('span');
    badge.className = `badge ${PRIORITY_CLASS[t.priority] || 'bg-secondary'}`;
    badge.textContent = t.priority; // colour + text
    prioTd.appendChild(badge);

    const statusTd = document.createElement('td');
    const sel = document.createElement('select');
    sel.className = 'form-select form-select-sm';
    sel.setAttribute('aria-label', `Status for ticket ${t.title}`);
    for (const [value, label] of STATUSES) sel.appendChild(new Option(label, value));
    sel.value = t.status;
    sel.dataset.current = t.status;
    sel.disabled = t.status === 'Closed';
    sel.addEventListener('change', () => changeStatus(sel, t.id));
    statusTd.appendChild(sel);

    const dateTd = document.createElement('td');
    dateTd.textContent = new Date(t.createdDate).toLocaleString();

    tr.append(titleTd, prioTd, statusTd, dateTd);
    return tr;
  }

  async function changeStatus(sel, id) {
    const previous = sel.dataset.current;
    sel.disabled = true;
    try {
      const res = await fetch(`${API}/${id}/status`, {
        method: 'PATCH',
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        body: JSON.stringify({ status: sel.value })
      });
      if (res.status === 409) throw new Error('This ticket is already closed and cannot change status.');
      if (res.status === 404) throw new Error('This ticket no longer exists.');
      if (!res.ok) throw new Error(`Update failed (${res.status}).`);
      const updated = await res.json();
      sel.value = updated.status;
      sel.dataset.current = updated.status;
      sel.disabled = updated.status === 'Closed';
      flash('Status updated.', 'success');
    } catch (e) {
      sel.value = previous;
      sel.disabled = previous === 'Closed';
      flash(e.message, 'danger');
    }
  }

  search.addEventListener('input', () => {        // wait until typing pauses
    clearTimeout(debounceTimer);
    debounceTimer = setTimeout(load, 400);
  });
  statusFilter.addEventListener('change', load);
  $('retry').addEventListener('click', load);
  load();
})();
