import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import api, { getErrorMessage } from '../api.js';

export default function EditRequestPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [request, setRequest] = useState(null);
  const [description, setDescription] = useState('');
  const [details, setDetails] = useState('');
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  useEffect(() => {
    api.get('/GetRequestById', { params: { reqId: id } }).then(({ data }) => {
      setRequest(data); setDescription(data.description || ''); setDetails(data.details || '');
    }).catch((err) => setError(getErrorMessage(err)));
  }, [id]);
  const submit = async (event) => {
    event.preventDefault(); setError(''); setBusy(true);
    try {
      await api.put('/UpdateRequest', { ...request, description: description.trim(), details: details.trim(), justification: request.justification || "Updated request" });
      navigate('/dashboard', { replace: true });
    } catch (err) { setError(getErrorMessage(err)); }
    finally { setBusy(false); }
  };
  return <>
    <div className="breadcrumb"><Link to="/dashboard">Dashboard</Link><span>/</span> Update Request</div>
    <section className="panel narrow-panel form-panel">
      <span className="eyebrow teal">EDIT SERVICE REQUEST</span><h1>Update Request</h1>
      <p className="muted">Update the description and details while the request is still open.</p>
      {error && <div className="alert alert-error">{error}</div>}
      {!request && !error ? <div className="loading-state">Loading request…</div> : request && <form onSubmit={submit} className="stack-form">
        <div className="readonly-grid"><div><span>Request ID</span><strong>#{request.requestId}</strong></div><div><span>Created On</span><strong>{new Date(request.raisedOn).toLocaleString()}</strong></div></div>
        <label className="field-label" htmlFor="edit-description">Description <span className="required">*</span></label>
        <input id="edit-description" className="input" required maxLength={50} value={description} onChange={(e) => setDescription(e.target.value)} />
        <label className="field-label" htmlFor="edit-details">Details <span className="required">*</span></label>
        <textarea id="edit-details" className="input textarea" required maxLength={100} rows={4} value={details} onChange={(e) => setDetails(e.target.value)} />
        <div className="form-actions"><Link className="button button-secondary" to="/dashboard">Cancel</Link><button className="button button-primary" disabled={busy}>{busy ? 'Saving…' : 'Save Changes'}</button></div>
      </form>}
    </section>
  </>;
}
