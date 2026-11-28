import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import api, { getErrorMessage } from '../api.js';

export default function DeleteRequestPage() {
  const { id } = useParams();
  const [request, setRequest] = useState(null);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    api.get('/GetRequestById', { params: { reqId: id } })
      .then((response) => setRequest(response.data))
      .catch((err) => setError(getErrorMessage(err)));
  }, [id]);

  const confirmDelete = async () => {
    setBusy(true); setError(''); setSuccess('');
    try { await api.get('/Delete', { params: { id } }); setSuccess(`Request #${id} deleted successfully.`); setRequest(null); }
    catch (err) { setError(getErrorMessage(err)); setBusy(false); }
  };

  return <>
    <div className="breadcrumb"><Link to="/dashboard">Dashboard</Link><span>/</span> Delete Request</div>
    <section className="panel narrow-panel form-panel">
      <span className="eyebrow teal">REQUEST DETAILS</span><h1>Delete Request</h1>
      <p className="muted">Are you sure you want to delete this?</p>
      {error && <div className="alert alert-error">{error}</div>}
      {success && <><div className="alert alert-success">{success}</div><div className="form-actions"><Link className="button button-primary" to="/dashboard">Back to List</Link></div></>}
      {!request && !error && !success ? <div className="loading-state">Loading request…</div> : request && <>
        <div className="readonly-grid">
          <div><span>Request ID</span><strong>#{request.requestId}</strong></div>
          <div><span>Description</span><strong>{request.description}</strong></div>
          <div><span>Details</span><strong>{request.details}</strong></div>
          <div><span>Creation Date</span><strong>{new Date(request.raisedOn).toLocaleString()}</strong></div>
          <div><span>Request Status</span><strong>{request.status?.description || (request.reqStatus === 2 ? 'Closed' : 'New')}</strong></div>
        </div>
        <div className="alert alert-warning">This action permanently deletes the selected service request.</div>
        <div className="form-actions"><Link className="button button-secondary" to="/dashboard">Back to List</Link><button className="button button-danger" onClick={confirmDelete} disabled={busy}>{busy ? 'Deleting…' : 'Delete Request'}</button></div>
      </>}
    </section>
  </>;
}
