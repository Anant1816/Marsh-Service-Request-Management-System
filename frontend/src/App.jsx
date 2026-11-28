import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './context/AuthContext.jsx';
import ProtectedRoute from './components/ProtectedRoute.jsx';
import AppShell from './components/AppShell.jsx';
import LoginPage from './pages/LoginPage.jsx';
import UserDashboard from './pages/UserDashboard.jsx';
import AdminDashboard from './pages/AdminDashboard.jsx';
import NewRequestPage from './pages/NewRequestPage.jsx';
import DeleteRequestPage from './pages/DeleteRequestPage.jsx';
import EditRequestPage from './pages/EditRequestPage.jsx';
import ReopenRequestPage from './pages/ReopenRequestPage.jsx';

function DashboardRedirect() {
  const { isAuthenticated, user } = useAuth();
  if (!isAuthenticated) return <Navigate to="/login" replace />;
  return user?.role === 'Admin' ? <AdminDashboard /> : <UserDashboard />;
}

export default function App() {
  return <Routes>
    <Route path="/login" element={<LoginPage />} />
    <Route element={<ProtectedRoute />}>
      <Route element={<AppShell />}>
        <Route path="/dashboard" element={<DashboardRedirect />} />
        <Route element={<ProtectedRoute roles={['User']} />}>
            <Route path="/requests/new" element={<NewRequestPage />} />
          <Route path="/requests/:id/edit" element={<EditRequestPage />} />
          <Route path="/requests/:id/delete" element={<DeleteRequestPage />} />
          <Route path="/requests/:id/reopen" element={<ReopenRequestPage />} />
        </Route>
      </Route>
    </Route>
    <Route path="/" element={<Navigate to="/dashboard" replace />} />
    <Route path="*" element={<Navigate to="/dashboard" replace />} />
  </Routes>;
}
