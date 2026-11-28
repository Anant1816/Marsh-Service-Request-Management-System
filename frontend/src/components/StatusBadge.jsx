export default function StatusBadge({ status }) {
  const normalized = (status || 'Unknown').toLowerCase();
  return <span className={`status-badge ${normalized === 'closed' ? 'status-closed' : 'status-open'}`}>{status || 'Unknown'}</span>;
}
