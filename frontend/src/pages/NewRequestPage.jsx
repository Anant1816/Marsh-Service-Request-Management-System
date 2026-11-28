import { useState } from 'react';
import { Link } from 'react-router-dom';
import api, { getErrorMessage } from '../api.js';
import { useAuth } from '../context/AuthContext.jsx';

export default function NewRequestPage() {
  const { user } = useAuth();
  const [description, setDescription] = useState('');
  const [details, setDetails] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [busy, setBusy] = useState(false);

  const submit = async (event) => {
    event.preventDefault(); setError(''); setSuccess(''); setBusy(true);
    try {
      const response = await api.post('/CreateNewServiceRequest', {
        description: description.trim(),
        details: details.trim(),
        raisedBy: user.userName,
        raisedOn: new Date().toISOString(),
        justification: 'New request',
        reqStatus: 1,
      });
      setSuccess(response.data.message || `Request Added Successfully. Your request Id is ${response.data.requestId}`);
    } catch (err) { setError(getErrorMessage(err)); }
    finally { setBusy(false); }
  };

  return <>
    <div className="breadcrumb"><Link to="/dashboard">Dashboard</Link><span>/</span> Raise New Request</div>
    <section className="form-panel panel narrow-panel">
      <div className="form-heading"><span className="eyebrow teal">NEW SERVICE REQUEST</span><h1>Raise New Request</h1><p>Provide a short description and explain the issue you are experiencing.</p></div>
      {error && <div className="alert alert-error">{error}</div>}
      {success && <div className="alert alert-success">{success}</div>}
      {success ? <div className="form-actions"><Link className="button button-primary" to="/dashboard">Back to List</Link><button className="button button-secondary" type="button" onClick={() => { setSuccess(''); setDescription(''); setDetails(''); }}>Raise Another Request</button></div> : <form onSubmit={submit} className="stack-form">
        <label className="field-label" htmlFor="description">Description <span className="required">*</span></label>
        <input id="description" className="input" value={description} onChange={(e) => setDescription(e.target.value)} required maxLength={50} placeholder="e.g. Laptop not starting" />
        <div className="field-hint">Maximum 50 characters.</div>
        <label className="field-label" htmlFor="details">Details <span className="required">*</span></label>
        <textarea id="details" className="input textarea" value={details} onChange={(e) => setDetails(e.target.value)} required maxLength={100} rows={5} placeholder="Describe the issue and any error message (max 100 characters)." />
        <div className="field-hint">Maximum 100 characters.</div>
        <div className="form-actions"><Link className="button button-secondary" to="/dashboard">Back to List</Link><button className="button button-primary" disabled={busy}>{busy ? 'Saving…' : 'Save Request'}</button></div>
      </form>}
    </section>
  </>;
}
