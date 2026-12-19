function Manage() {
  const [events, setEvents] = useState([]);
  const [cats, setCats] = useState([]);
  const [message, setMessage] = useState(null);
  const [viewing, setViewing] = useState(null);
  const empty = { title: '', description: '', venue: '', startsAt: '', capacity: 10, categoryId: '' };
  const [form, setForm] = useState(empty);
  const set = (key) => (e) => setForm({ ...form, [key]: e.target.value });

  async function load() {
    try {
      const [ev, c] = await Promise.all([api('/events'), api('/events/categories')]);
      setEvents(ev);
      setCats(c);
      setForm((f) => (f.categoryId || !c.length ? f : { ...f, categoryId: c[0].id }));
    } catch (err) {
      setMessage({ text: err.message, error: true });
    }
  }
  useEffect(() => { load(); }, []);

  async function run(action, okText) {
    setMessage(null);
    try { await action(); setMessage({ text: okText }); load(); }
    catch (err) { setMessage({ text: err.message, error: true }); }
  }

  function create(e) {
    e.preventDefault();
    run(async () => {
      await api('/events', {
        method: 'POST',
        body: {
          title: form.title,
          description: form.description,
          venue: form.venue,
          startsAtUtc: new Date(form.startsAt).toISOString(),
          capacity: Number(form.capacity),
          categoryId: Number(form.categoryId)
        }
      });
      setForm({ ...empty, categoryId: form.categoryId });
    }, 'Event created as a draft. Publish it when you are ready.');
  }

  async function showBookings(ev) {
    try { setViewing({ event: ev, rows: await api(`/events/${ev.id}/bookings`) }); }
    catch (err) { setMessage({ text: err.message, error: true }); }
  }

  return (
    <>
      <h2>Manage events</h2>
      {message && <div className={'msg' + (message.error ? ' error' : '')}>{message.text}</div>}

      <div className="card">
        <h3>New event</h3>
        <form onSubmit={create}>
          <label>Title</label>
          <input value={form.title} onChange={set('title')} required />
          <label>Description</label>
          <textarea rows="2" value={form.description} onChange={set('description')} required />
          <label>Venue</label>
          <input value={form.venue} onChange={set('venue')} required />
          <label>Starts at</label>
          <input type="datetime-local" value={form.startsAt} onChange={set('startsAt')} required />
          <label>Capacity</label>
          <input type="number" min="1" value={form.capacity} onChange={set('capacity')} required />
          <label>Category</label>
          <select value={form.categoryId} onChange={set('categoryId')} required>
            {cats.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
          </select>
          <button className="primary">Create event</button>
        </form>
      </div>

      <div className="card" style={{ overflowX: 'auto' }}>
        <table>
          <thead><tr><th>Event</th><th>When</th><th>Booked</th><th>Status</th><th></th></tr></thead>
          <tbody>
            {events.map((e) => (
              <tr key={e.id}>
                <td>{e.title}</td>
                <td>{formatDate(e.startsAtUtc)}</td>
                <td>{e.capacity - e.seatsLeft} / {e.capacity}</td>
                <td><span className={"tag " + e.status}>{e.status}</span>
</td>
                <td>
                  {e.status === 'Draft' && <button className="primary" onClick={() => run(() => api(`/events/${e.id}/publish`, { method: 'POST' }), 'Event published.')}>Publish</button>}{' '}
                  <button className="primary" onClick={() => showBookings(e)}>Bookings</button>{' '}
                  {(e.status === 'Draft' || e.status === 'Published') && <button className="danger" onClick={() => confirm('Cancel this event?') && run(() => api(`/events/${e.id}/cancel`, { method: 'POST' }), 'Event cancelled.')}>Cancel</button>}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {viewing && (
        <div className="card">
          <h3>Bookings for {viewing.event.title}</h3>
          {viewing.rows.length === 0 ? <p className="muted">No bookings yet.</p> : (
            <table>
              <thead><tr><th>Name</th><th>Email</th><th>Status</th><th>Booked</th></tr></thead>
              <tbody>
                {viewing.rows.map((r) => (
                  <tr key={r.id}><td>{r.fullName}</td><td>{r.email}</td><td><span className={"tag " + r.status}>{r.status}</span>
</td><td>{formatDate(r.createdAtUtc)}</td></tr>
                ))}
              </tbody>
            </table>
          )}
          <button className="primary" onClick={() => setViewing(null)}>Close</button>
        </div>
      )}
    </>
  );
}
