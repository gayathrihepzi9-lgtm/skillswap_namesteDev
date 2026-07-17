import { useEffect, useState } from 'react';
import { apiFetch } from '../api';
import { useAuth } from '../auth/AuthContext';

const skills = [
  { id: 1, name: 'C#' }, { id: 2, name: 'React' },
  { id: 3, name: 'SQL Server' }, { id: 4, name: 'Docker' }
];

function DiscoverPage() {
  const { user } = useAuth();
  const [skillId, setSkillId] = useState('1');
  const [searchIntent, setSearchIntent] = useState('Learn');
  const [matches, setMatches] = useState([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState('');
  const [showModal, setShowModal] = useState(false);
  const [selectedMatch, setSelectedMatch] = useState(null);
  const [offeredSkillId, setOfferedSkillId] = useState('');
  const [requestedSkillId, setRequestedSkillId] = useState('');
  const [notes, setNotes] = useState('');

  const searchingFor = searchIntent === 'Learn' ? 'Teach' : 'Learn';
  const selectedSkill = skills.find((skill) => skill.id === Number(skillId));
  const searchTitle = searchIntent === 'Learn' ? `People who teach ${selectedSkill?.name}` : `People who want to learn ${selectedSkill?.name}`;

  const handleSearch = async () => {
    if (!skillId) return setMessage('Choose a skill to search.');
    setLoading(true); setMessage('');
    try {
      const exclude = user?.id ? `&excludeUserId=${user.id}` : '';
      const response = await apiFetch(`/matches/search?skillId=${skillId}&preferenceType=${searchingFor}${exclude}`);
      if (!response.ok) throw new Error('Failed to search for people');
      const data = await response.json();
      setMatches(data);
      if (!data.length) setMessage(`No one is currently marked as wanting to ${searchIntent.toLowerCase()} ${selectedSkill?.name}.`);
    } catch (error) { setMessage(error.message); } finally { setLoading(false); }
  };

  const openRequest = (match) => {
    setSelectedMatch(match);
    setOfferedSkillId(searchIntent === 'Teach' ? skillId : '');
    setRequestedSkillId(searchIntent === 'Learn' ? skillId : '');
    setShowModal(true);
  };

  const handleSubmitRequest = async () => {
    if (!user?.id) return setMessage('Sign in again to send a request.');
    if (!offeredSkillId || !requestedSkillId) return setMessage('Select both skills for the exchange.');
    try {
      const response = await apiFetch(`/exchanges?userId=${user.id}`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ receiverId: selectedMatch.userId, requestedSkillId: Number(requestedSkillId), offeredSkillId: Number(offeredSkillId), notes })
      });
      if (!response.ok) throw new Error('Failed to create exchange request');
      setMessage('Exchange request sent!'); setShowModal(false); setNotes('');
    } catch (error) { setMessage(error.message); }
  };

  useEffect(() => { handleSearch(); }, []);

  return (
    <section>
      <div className="page-heading discover-heading">
        <div><p className="eyebrow">DISCOVER</p><h1>Find your next learning partner.</h1><p>Search by a skill, then choose whether you want to learn it or teach it.</p></div>
      </div>
      <div className="search-panel card">
        <label>Skill<select value={skillId} onChange={(event) => setSkillId(event.target.value)}>{skills.map((skill) => <option value={skill.id} key={skill.id}>{skill.name}</option>)}</select></label>
        <label>I want to<select value={searchIntent} onChange={(event) => setSearchIntent(event.target.value)}><option value="Learn">Learn this skill</option><option value="Teach">Teach this skill</option></select></label>
        <button className="button primary" onClick={handleSearch}>Search people</button>
      </div>
      <div className="results-heading"><h2>{searchTitle}</h2>{matches.length > 0 && <span>{matches.length} result{matches.length === 1 ? '' : 's'}</span>}</div>
      {message && <p className={`message ${message.includes('Failed') ? 'error' : 'success'}`}>{message}</p>}
      {loading && <div className="loading">Searching the community…</div>}
      <div className="match-grid">
        {matches.map((match) => <article className="card match-card" key={match.userId}>
          <div className="match-top"><div className="avatar">{match.name.charAt(0)}</div><div><h2>{match.name}</h2><p className="score">{searchIntent === 'Learn' ? `Teaches ${selectedSkill?.name}` : `Wants to learn ${selectedSkill?.name}`}</p></div></div>
          <p className="bio">{match.bio || 'Ready to share knowledge and learn something new.'}</p>
          <div className="skill-context"><div><small>CAN TEACH</small><p>{match.teachSkills.join(', ') || '—'}</p></div><div><small>WANTS TO LEARN</small><p>{match.learnSkills.join(', ') || '—'}</p></div></div>
          <button className="button primary full-button" onClick={() => openRequest(match)}>Request exchange</button>
        </article>)}
      </div>
      {!loading && !matches.length && !message && <div className="empty-state">Use the filters above to find people by skill.</div>}

      {showModal && selectedMatch && <div className="modal-backdrop" role="presentation"><div className="modal card" role="dialog" aria-modal="true" aria-labelledby="exchange-title">
        <button className="modal-close" onClick={() => setShowModal(false)} aria-label="Close">×</button>
        <p className="eyebrow">NEW EXCHANGE</p><h2 id="exchange-title">Connect with {selectedMatch.name}</h2><p>{searchIntent === 'Learn' ? `${selectedMatch.name} teaches ${selectedSkill?.name}. Choose what you can offer in return.` : `${selectedMatch.name} wants to learn ${selectedSkill?.name}. Choose what you would like to learn in return.`}</p>
        <div className="form-grid modal-form">
          <label>I'll offer<select value={offeredSkillId} onChange={(event) => setOfferedSkillId(event.target.value)}><option value="">Select a skill</option>{skills.map((skill) => <option value={skill.id} key={skill.id}>{skill.name}</option>)}</select></label>
          <label>I want to learn<select value={requestedSkillId} onChange={(event) => setRequestedSkillId(event.target.value)}><option value="">Select a skill</option>{skills.map((skill) => <option value={skill.id} key={skill.id}>{skill.name}</option>)}</select></label>
          <label className="full-width">Add a note<textarea placeholder="Introduce yourself or suggest a topic…" value={notes} onChange={(event) => setNotes(event.target.value)} /></label>
        </div>
        <div className="modal-actions"><button className="button ghost" onClick={() => setShowModal(false)}>Cancel</button><button className="button primary" onClick={handleSubmitRequest}>Send request</button></div>
      </div></div>}
    </section>
  );
}

export default DiscoverPage;
