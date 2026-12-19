function MyBookings() {
  const [rows, setRows] = useState([]);
  const [message, setMessage] = useState(null);

  async function load() {
    try { setRows(await api('/bookings/mine')); }
    catch (err) { setMessage({ text: err.message, error: true }); }
  }
  useEffect(() => { load(); }, []);

  async function cancel(id) {
    if (!confirm('Cancel this booking?')) return;
    try {
      await api(`/bookings/${id}/cancel`, { method: 'POST' });
      setMessage({ text: 'Booking cancelled.' });
      load();
    } catch (err) {
      setMessage({ text: err.message, error: true });
    }
  }

  return (
    <>
      <h2>My bookings</h2>
      {message && <div className={'msg' + (message.error ? ' error' : '')}>{message.text}</div>}
      {rows.length === 0 ? <p className="muted">You have no bookings yet.</p> : (
        <table>
          <thead><tr><th>Event</th><th>When</th><th>Venue</th><th>Status</th><th></th></tr></thead>
          <tbody>
            {rows.map((b) => (
              <tr key={b.id}>
                <td>{b.eventTitle}</td>
                <td>{formatDate(b.startsAtUtc)}</td>
                <td>{b.venue}</td>
                <td><span className={"tag " + b.status}>{b.status}</span>
</td>
                <td>{b.status !== 'Cancelled' && <button className="danger" onClick={() => cancel(b.id)}>Cancel</button>}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}

function Reports() {
  const [data, setData] = useState(null);
  const [error, setError] = useState('');
  useEffect(() => {
    api('/reports/summary').then(setData).catch((err) => setError(err.message));
  }, []);

  if (error) return <div className="msg error">{error}</div>;
  if (!data) return <p className="muted">Loading...</p>;

  const t = data.totals;
  return (
    <>
      <h2>Reports</h2>
      <div className="card">
        Events: <b>{t.events}</b> ({t.published} published) &middot; Confirmed: <b>{t.confirmed}</b> &middot;
        Waitlisted: <b>{t.waitlisted}</b> &middot; Cancelled: <b>{t.cancelled}</b>
      </div>
      <div className="card" style={{ overflowX: 'auto' }}>
        <table>
          <thead><tr><th>Event</th><th>Status</th><th>Capacity</th><th>Confirmed</th><th>Waitlisted</th><th>Cancelled</th><th>Filled</th></tr></thead>
          <tbody>
            {data.perEvent.map((r) => (
              <tr key={r.id}>
                <td>{r.title}</td><td>{r.status}</td><td>{r.capacity}</td>
                <td>{r.confirmed}</td><td>{r.waitlisted}</td><td>{r.cancelled}</td>
                <td>{r.fillPercent}%</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}

function Users() {
  const [users, setUsers] = useState([]);
  const [message, setMessage] = useState(null);

  async function load() {
    try { setUsers(await api('/users')); }
    catch (err) { setMessage({ text: err.message, error: true }); }
  }
  useEffect(() => { load(); }, []);

  async function setRole(id, role) {
    try {
      await api(`/users/${id}/role`, { method: 'PUT', body: { role } });
      setMessage({ text: 'Role updated. The person must sign in again to get the new role.' });
      load();
    } catch (err) {
      setMessage({ text: err.message, error: true });
    }
  }

  return (
    <>
      <h2>Users and roles</h2>
      {message && <div className={'msg' + (message.error ? ' error' : '')}>{message.text}</div>}
      <div className="card" style={{ overflowX: 'auto' }}>
        <table>
          <thead><tr><th>Name</th><th>Email</th><th>Role</th></tr></thead>
          <tbody>
            {users.map((u) => (
              <tr key={u.id}>
                <td>{u.fullName}</td>
                <td>{u.email}</td>
                <td>
                  <select value={u.roles[0] || ''} onChange={(e) => setRole(u.id, e.target.value)}>
                    {['Participant', 'Organiser', 'SuperAdmin'].map((r) => <option key={r}>{r}</option>)}
                  </select>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
