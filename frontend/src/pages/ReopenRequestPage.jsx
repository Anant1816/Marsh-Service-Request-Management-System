import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import api, { getErrorMessage } from '../api.js';

export default function ReopenRequestPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [request, setRequest] = useState(null);
  const [justification, setJustification] = useState('');
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    api.get('/GetRequestById', { params: { reqId: id } })
      .then((response) => setRequest(response.data))
      .catch((err) => setError(getErrorMessage(err)));
  }, [id]);

  const submit = async (event) => {
    event.preventDefault(); setError(''); setBusy(true);
    try {
      await api.post('/reopen', {
        requestId: request.requestId, description: request.description, details: request.details,
        raisedBy: request.raisedBy, raisedOn: request.raisedOn, reqStatus: request.reqStatus,
        justification: justification.trim(),
      });
      navigate('/dashboard', { replace: true });
    } catch (err) { setError(getErrorMessage(err)); }
    finally { setBusy(false); }
  };

  return <>
    <div className="breadcrumb"><Link to="/dashboard">Dashboard</Link><span>/</span> Re-open Request</div>
    <section className="panel narrow-panel form-panel">
      <span className="eyebrow teal">REQUEST FOLLOW-UP</span><h1>Re-open Request</h1>
      <p className="muted">Tell us why you are not satisfied with the action taken. Other request fields are read-only.</p>
      {error && <div className="alert alert-error">{error}</div>}
      {!request && !error ? <div className="loading-state">Loading request…</div> : request && <form onSubmit={submit} className="stack-form">
        <div className="readonly-grid">
          <div><span>Request ID</span><strong>#{request.requestId}</strong></div>
          <div><span>Description</span><strong>{request.description}</strong></div>
          <div><span>Details</span><strong>{request.details}</strong></div>
          <div><span>Creation Date</span><strong>{new Date(request.raisedOn).toLocaleString()}</strong></div>
        </div>
        <label className="field-label" htmlFor="justification">Justification <span className="required">*</span></label>
        <textarea id="justification" className="input textarea" rows={4} required maxLength={50} value={justification} onChange={(e) => setJustification(e.target.value)} placeholder="Explain why this request needs to be reopened (max 50 characters)." />
        <div className="field-hint">Mandatory. Maximum 50 characters.</div>
        <div className="form-actions"><Link className="button button-secondary" to="/dashboard">Back to List</Link><button className="button button-primary" disabled={busy}>{busy ? 'Submitting…' : 'Re-open Request'}</button></div>
      </form>}
    </section>
  </>;
}
