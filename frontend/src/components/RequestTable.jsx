import StatusBadge from './StatusBadge.jsx';

function formatDate(value) {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? value : date.toLocaleString();
}

export default function RequestTable({ requests = [], mode = 'user', onClose, onDelete, onReopen, onEdit }) {
  const isAdmin = mode === 'admin';
  if (!requests.length) return <div className="empty-state"><span className="empty-icon">▤</span><strong>No service requests found</strong><span>New requests will appear here.</span></div>;

  return (
    <div className="table-wrap">
      <table className="request-table">
        <thead><tr>
          <th>Request ID</th><th>Description</th><th>Details</th>
          {isAdmin && <th>Requested By</th>}
          <th>Creation Date</th><th>Request Status</th><th>Action</th>
        </tr></thead>
        <tbody>
          {requests.map((request) => {
            const status = request.status?.description || request.status?.Description || (request.reqStatus === 2 ? 'Closed' : 'New');
            return <tr key={request.requestId}>
              <td className="id-cell">#{request.requestId}</td>
              <td className="description-cell">{request.description}</td>
              <td>{request.details}</td>
              {isAdmin && <td>{request.raisedBy}</td>}
              <td>{formatDate(request.raisedOn)}</td>
              <td><StatusBadge status={status} /></td>
              <td><div className="table-actions">
                {isAdmin && status !== 'Closed' && <button className="link-button" onClick={() => onClose?.(request.requestId)}>Close Request</button>}
                {!isAdmin && status !== 'Closed' && <button className="link-button" onClick={() => onEdit?.(request.requestId)}>Update</button>}
                {!isAdmin && status === 'Closed' && <button className="link-button" onClick={() => onReopen?.(request.requestId)}>Re-open</button>}
                {!isAdmin && <button className="link-button danger-link" onClick={() => onDelete?.(request.requestId)}>Delete</button>}
                {isAdmin && status === 'Closed' && <span className="muted">—</span>}
              </div></td>
            </tr>;
          })}
        </tbody>
      </table>
    </div>
  );
}
