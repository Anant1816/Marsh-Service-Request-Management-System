import { useCallback, useEffect, useState } from 'react';
import api, { getErrorMessage } from '../api.js';
import RequestTable from '../components/RequestTable.jsx';

export default function AdminDashboard() {
  const [requests, setRequests] = useState([]);
  const [searchName, setSearchName] = useState('');
  const [summaryName, setSummaryName] = useState('');
  const [summary, setSummary] = useState(null);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [loading, setLoading] = useState(true);
  const [summaryBusy, setSummaryBusy] = useState(false);

  const loadAll = useCallback(async () => {
    setLoading(true); setError('');
    try {
      const response = await api.get('/GetAllRequest');
      setRequests(response.data || []);
    } catch (err) {
      if (err.response?.status === 404) setRequests([]);
      else setError(getErrorMessage(err));
    } finally { setLoading(false); }
  }, []);
  useEffect(() => { loadAll(); }, [loadAll]);

  const searchRequests = async (event) => {
    event.preventDefault(); setNotice(''); setError(''); setSummary(null);
    if (!searchName.trim()) { await loadAll(); return; }
    try {
      const response = await api.get('/GetRequestByuserName', { params: { userName: searchName.trim() } });
      setRequests(response.data || []);
      setNotice(`Showing requests raised by ${searchName.trim()}.`);
    } catch (err) {
      if (err.response?.status === 404) setRequests([]);
      else setError(getErrorMessage(err));
    }
  };

  const closeRequest = async (id) => {
    setError(''); setNotice('');
    try {
      await api.get('/CloseRequest', { params: { id } });
      setNotice(`Request #${id} has been closed.`);
      await loadAll();
    } catch (err) { setError(getErrorMessage(err)); }
  };

  const generateSummary = async (event) => {
    event.preventDefault(); setError(''); setNotice(''); setSummary(null);
    if (!summaryName.trim()) { setError('Enter a username to generate the request summary.'); return; }
    setSummaryBusy(true);
    try {
      const response = await api.get('/GetSummary', { params: { userName: summaryName.trim() }, timeout: 100000 });
      setSummary(response.data);
    } catch (err) { setError(getErrorMessage(err, 'Unable to generate summary.')); }
    finally { setSummaryBusy(false); }
  };

  const clearSearch = () => { setSearchName(''); setNotice(''); setError(''); loadAll(); };

  return <>
    <section className="page-heading">
      <div><span className="eyebrow teal">ADMINISTRATOR WORKSPACE</span><h1>Service Desk Overview</h1><p>Review employee requests, resolve issues, and generate AI insights.</p></div>
      <div className="metric-chip"><span className="metric-number">{requests.length}</span><span>Visible requests</span></div>
    </section>
    {error && <div className="alert alert-error">{error}</div>}
    {notice && <div className="alert alert-success">{notice}</div>}

    <section className="panel">
      <div className="panel-heading"><div><h2>Search Requests</h2><p>Enter a username to view that employee’s service requests.</p></div></div>
      <form className="toolbar-form" onSubmit={searchRequests}>
        <div className="search-field"><span>⌕</span><input className="input" value={searchName} onChange={(e) => setSearchName(e.target.value)} placeholder="Enter requester username" maxLength={20} /></div>
        <button className="button button-primary" type="submit">Search</button>
        <button className="button button-secondary" type="button" onClick={clearSearch}>Clear</button>
      </form>
      {loading ? <div className="loading-state">Loading service requests…</div> : <RequestTable requests={requests} mode="admin" onClose={closeRequest} />}
    </section>

    <section className="panel ai-panel">
      <div className="ai-title-row"><div className="ai-icon">✦</div><div><span className="eyebrow teal">AZURE AI FOUNDRY</span><h2>Generate AI Agent Summary</h2><p>Generate an evidence-based summary of an employee’s request history.</p></div></div>
      <form className="toolbar-form summary-form" onSubmit={generateSummary}>
        <div className="search-field"><span>⌕</span><input className="input" value={summaryName} onChange={(e) => setSummaryName(e.target.value)} placeholder="Enter username (e.g. rahul)" maxLength={20} /></div>
        <button className="button button-primary" disabled={summaryBusy}>{summaryBusy ? 'Generating…' : '✦ Generate AI Agent Summary'}</button>
        <button className="button button-secondary" type="button" onClick={() => { setSummary(null); setSummaryName(''); }}>Reset</button>
      </form>
      {summary && <div className="summary-result">
        <div className="summary-topline"><div><span className="eyebrow teal">AI SERVICE REQUEST SUMMARY</span><h3>{summary.userName}</h3></div><span className="count-pill">{summary.totalRequests} total requests</span></div>
        <div className="summary-stats">
          <div><strong>{summary.totalRequests}</strong><span>Total Requests</span></div>
          <div><strong>{summary.openRequests}</strong><span>Open Requests</span></div>
          <div><strong>{summary.closedRequests}</strong><span>Closed Requests</span></div>
        </div>
        <div className="summary-markdown">{summary.aiSummary || 'The agent did not return a summary.'}</div>
      </div>}
    </section>
  </>;
}
