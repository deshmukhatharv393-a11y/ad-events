function Login({ onLogin }) {
  const [mode, setMode] = useState('login');
  const [form, setForm] = useState({ fullName: '', email: '', password: '' });
  const [error, setError] = useState('');
  const set = (key) => (e) => setForm({ ...form, [key]: e.target.value });

  async function submit(e) {
    e.preventDefault();
    setError('');
    try {
      const body = mode === 'login' ? { email: form.email, password: form.password } : form;
      onLogin(await api('/auth/' + mode, { method: 'POST', body }));
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <div className="card auth">
      <h2>{mode === 'login' ? 'Sign in' : 'Create account'}</h2>
      {error && <div className="msg error">{error}</div>}
      <form onSubmit={submit}>
        {mode === 'register' && (
          <>
            <label>Full name</label>
            <input value={form.fullName} onChange={set('fullName')} required />
          </>
        )}
        <label>Email</label>
        <input type="email" value={form.email} onChange={set('email')} required />
        <label>Password</label>
        <input type="password" value={form.password} onChange={set('password')} required />
        <button className="primary">{mode === 'login' ? 'Sign in' : 'Register'}</button>
      </form>
      <p className="muted">
        {mode === 'login' ? 'New here? ' : 'Already registered? '}
        <a href="#" onClick={(e) => { e.preventDefault(); setError(''); setMode(mode === 'login' ? 'register' : 'login'); }}>
          {mode === 'login' ? 'Create an account' : 'Sign in'}
        </a>
      </p>
    </div>
  );
}

function Events({ user }) {
  const [events, setEvents] = useState([]);
  const [message, setMessage] = useState(null);
  const isParticipant = user.roles.includes('Participant');

  async function load() {
    try { setEvents(await api('/events')); }
    catch (err) { setMessage({ text: err.message, error: true }); }
  }
  useEffect(() => { load(); }, []);

  async function book(id) {
    setMessage(null);
    try {
      const booking = await api(`/events/${id}/book`, { method: 'POST' });
      setMessage({ text: `Your booking is ${booking.status}.` });
      load();
    } catch (err) {
      setMessage({ text: err.message, error: true });
    }
  }

  return (
    <>
      <h2>Events</h2>
      {message && <div className={'msg' + (message.error ? ' error' : '')}>{message.text}</div>}
      {events.length === 0 && <p className="muted">No events to show yet.</p>}
      {events.map((e) => (
        <div className="card" key={e.id}>
          <h3>{e.title} <span className={"tag " + e.status}>{e.status}</span>
<span className="tag">{e.categoryName}</span></h3>
          <div className="muted">{formatDate(e.startsAtUtc)} at {e.venue}</div>
          <p>{e.description}</p>
          <div className="muted">{e.seatsLeft} of {e.capacity} seats left</div>
          {isParticipant && (
            <button className="primary" onClick={() => book(e.id)}>
              {e.seatsLeft > 0 ? 'Book a seat' : 'Join waitlist'}
            </button>
          )}
        </div>
      ))}
    </>
  );
}

function App() {
  const [user, setUser] = useState(JSON.parse(sessionStorage.getItem('user') || 'null'));
  const [tab, setTab] = useState(null);

  function onLogin(res) {
    const u = { fullName: res.fullName, email: res.email, roles: res.roles };
    sessionStorage.setItem('token', res.token);
    sessionStorage.setItem('user', JSON.stringify(u));
    setTab(null);
    setUser(u);
  }
  function logout() {
    sessionStorage.clear();
    setTab(null);
    setUser(null);
  }

  if (!user) return <Login onLogin={onLogin} />;

  const isAdmin = user.roles.includes('SuperAdmin');
  const isStaff = isAdmin || user.roles.includes('Organiser');
  const tabs = isStaff
    ? [['manage', 'Manage events'], ['reports', 'Reports'], ...(isAdmin ? [['users', 'Users']] : [])]
    : [['events', 'Events'], ['mine', 'My bookings']];
  const current = tab || tabs[0][0];

  return (
    <>
      <header>
        <h1>adEvents</h1>
        {tabs.map(([key, label]) => (
          <button key={key} className={current === key ? 'active' : ''} onClick={() => setTab(key)}>{label}</button>
        ))}
        <span>{user.fullName} ({user.roles.join(', ')})</span>
        <button onClick={logout}>Sign out</button>
      </header>
      <main>
        {current === 'events' && <Events user={user} />}
        {current === 'mine' && <MyBookings />}
        {current === 'manage' && <Manage />}
        {current === 'reports' && <Reports />}
        {current === 'users' && <Users />}
      </main>
    </>
  );
}

ReactDOM.createRoot(document.getElementById('root')).render(<App />);
