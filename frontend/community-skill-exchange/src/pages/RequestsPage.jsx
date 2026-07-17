import { useEffect, useState } from 'react';
import { apiFetch } from '../api';
import { useAuth } from '../auth/AuthContext';

function RequestsPage() {
  const { user } = useAuth();
  const [exchanges, setExchanges] = useState([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState('');
  const handleFetchExchanges = async () => {
    if (!user?.id) return setMessage('Please sign in to view your exchanges.');
    setLoading(true); setMessage('');
    try { const response = await apiFetch(`/exchanges?userId=${user.id}`); if (!response.ok) throw new Error('Failed to fetch exchanges'); const data = await response.json(); setExchanges(data); if (!data.length) setMessage('No exchange requests yet.'); }
    catch (error) { setMessage(error.message); } finally { setLoading(false); }
  };
  const updateExchange = async (exchangeId, action) => { try { const response = await apiFetch(`/exchanges/${exchangeId}/${action}`, { method: 'PATCH' }); if (!response.ok) throw new Error(`Failed to ${action} exchange`); setMessage(`Exchange ${action}ed!`); handleFetchExchanges(); } catch (error) { setMessage(error.message); } };
  useEffect(() => { handleFetchExchanges(); }, [user?.id]);
  return <section>
    <div className="page-heading"><div><p className="eyebrow">YOUR EXCHANGES</p><h1>Keep your learning moving.</h1><p>Review skill exchange requests and respond when you are ready.</p></div><div className="user-search"><button className="button primary" onClick={handleFetchExchanges}>Refresh</button></div></div>
    {message && <p className={`message ${message.includes('Failed') ? 'error' : 'success'}`}>{message}</p>}{loading && <div className="loading">Loading your exchanges…</div>}
    <div className="request-list">{exchanges.map((exchange) => { const incoming = exchange.receiverId == user?.id; return <article className="card request-card" key={exchange.id}><div className="request-status"><span className={`status ${exchange.status.toLowerCase()}`}>{exchange.status}</span>{exchange.status === 'Pending' && <span className="request-type">{incoming ? 'Incoming request' : 'Sent request'}</span>}</div><div className="request-main"><div className="avatar small">{(incoming ? exchange.requesterName : exchange.receiverName).charAt(0)}</div><div><h2>{incoming ? exchange.requesterName : exchange.receiverName}</h2><p>{incoming ? 'wants to exchange skills with you' : 'is waiting for your response'}</p></div></div><div className="exchange-details"><div><small>THEY OFFER</small><strong>{incoming ? exchange.offeredSkillName : exchange.requestedSkillName}</strong></div><div><small>YOU OFFER</small><strong>{incoming ? exchange.requestedSkillName : exchange.offeredSkillName}</strong></div></div>{exchange.notes && <p className="note">“{exchange.notes}”</p>}{exchange.status === 'Pending' && incoming && <div className="card-actions"><button className="button ghost" onClick={() => updateExchange(exchange.id, 'decline')}>Decline</button><button className="button primary" onClick={() => updateExchange(exchange.id, 'accept')}>Accept exchange</button></div>}</article>; })}</div>
    {!loading && !exchanges.length && !message && <div className="empty-state">No requests to show yet.</div>}
  </section>;
}
export default RequestsPage;
