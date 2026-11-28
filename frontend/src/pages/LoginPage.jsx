import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext.jsx';
import { getErrorMessage } from '../api.js';

export default function LoginPage() {
  const { login, isAuthenticated, user } = useAuth();
  const navigate = useNavigate();
  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  if (isAuthenticated) return <Navigate to="/dashboard" replace />;

  const submit = async (event) => {
    event.preventDefault(); setError(''); setBusy(true);
    try {
      const loggedInUser = await login(userName.trim(), password);
      navigate(loggedInUser.role === 'Admin' ? '/dashboard' : '/dashboard', { replace: true });
    } catch (err) { setError(getErrorMessage(err, 'Login failed. Check your credentials.')); }
    finally { setBusy(false); }
  };

  return (
    <div className="login-page">
      <div className="login-aside">
        <div className="login-brand">Anant</div>
        <div className="login-aside-content">
          <span className="eyebrow">IT SUPPORT, MADE SIMPLE</span>
          <h1>Your one-stop portal for IT service requests.</h1>
          <p>Raise an issue, track progress, and stay informed from one secure workspace.</p>
          <div className="login-illustration"><span>⌘</span><div><i /><i /><i /></div></div>
        </div>
        <span className="login-footnote">Secure employee and administrator access</span>
      </div>
      <div className="login-panel">
        <form className="login-card" onSubmit={submit}>
          <span className="eyebrow teal">WELCOME BACK</span>
          <h2>User Login</h2>
          <p className="muted">Sign in using the account created by your administrator.</p>
          {error && <div className="alert alert-error" role="alert">{error}</div>}
          <label className="field-label" htmlFor="username">Username</label>
          <input id="username" className="input" value={userName} onChange={(e) => setUserName(e.target.value)} required maxLength={20} autoComplete="username" placeholder="Enter your username" />
          <label className="field-label" htmlFor="password">Password</label>
          <input id="password" className="input" type="password" value={password} onChange={(e) => setPassword(e.target.value)} required minLength={8} maxLength={20} autoComplete="current-password" placeholder="Enter your password" />
          <button className="button button-primary login-submit" disabled={busy}>{busy ? 'Signing in…' : 'Login'}</button>
          <div className="login-security"><span>⌑</span> Anonymous access is limited to this login screen.</div>
        </form>
      </div>
    </div>
  );
}
