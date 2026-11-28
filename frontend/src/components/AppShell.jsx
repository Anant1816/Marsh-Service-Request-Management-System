import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext.jsx';

export default function AppShell() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const isAdmin = user?.role === 'Admin';
  const handleLogout = () => { logout(); navigate('/login'); };

  return (
    <div className="app-shell">
      <header className="topbar">
        <Link to="/dashboard" className="brand" aria-label="Marsh home">
          <span className="brand-word">Anant</span>
          <span className="brand-divider" />
          <span className="brand-caption">IT SERVICE DESK</span>
        </Link>
        <div className="topbar-right">
          <span className="welcome">Welcome, <strong>{user?.userName}</strong></span>
          <span className="role-pill">{user?.role}</span>
          <button className="button button-ghost button-small" onClick={handleLogout}>Log out</button>
        </div>
      </header>
      <nav className="navstrip">
        <div className="nav-inner">
          <NavLink to="/dashboard" end>Dashboard</NavLink>
          {!isAdmin && <NavLink to="/requests/new">Raise New Request</NavLink>}
          {isAdmin && <span className="nav-note">Manage employee service requests</span>}
        </div>
      </nav>
      <main className="main-content"><Outlet /></main>
      <footer className="footer">IT Service Desk Management <span>•</span> Anant</footer>
    </div>
  );
}
