import { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api, { getErrorMessage } from '../api.js';
import { useAuth } from '../context/AuthContext.jsx';
import RequestTable from '../components/RequestTable.jsx';

export default function UserDashboard() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [requests, setRequests] = useState([]);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  const loadRequests = useCallback(async () => {
    setLoading(true); setError('');
    try {
      const response = await api.get('/GetRequestByuserName', { params: { userName: user.userName } });
      setRequests(response.data || []);
    } catch (err) {
      if (err.response?.status === 404) setRequests([]);
      else setError(getErrorMessage(err));
    } finally { setLoading(false); }
  }, [user.userName]);

  useEffect(() => { loadRequests(); }, [loadRequests]);

  const deleteRequest = (id) => navigate(`/requests/${id}/delete`);
  const editRequest = (id) => navigate(`/requests/${id}/edit`);
  const reopenRequest = (id) => navigate(`/requests/${id}/reopen`);

  return <>
    <section className="page-heading">
      <div><span className="eyebrow teal">EMPLOYEE WORKSPACE</span><h1>My Service Requests</h1><p>View and manage the IT issues you have raised.</p></div>
      <button className="button button-primary" onClick={() => navigate('/requests/new')}>＋ Raise New Request</button>
    </section>
    {error && <div className="alert alert-error">{error}</div>}
    <section className="panel">
      <div className="panel-heading"><div><h2>Request history</h2><p>All fields in this view are read-only.</p></div><span className="count-pill">{requests.length} requests</span></div>
      {loading ? <div className="loading-state">Loading your requests…</div> : <RequestTable requests={requests} mode="user" onDelete={deleteRequest} onReopen={reopenRequest} onEdit={editRequest} />}
    </section>
  </>;
}
