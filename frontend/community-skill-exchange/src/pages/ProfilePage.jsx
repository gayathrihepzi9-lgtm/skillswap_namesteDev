import { useEffect, useState } from 'react';
import { apiFetch } from '../api';
import { useAuth } from '../auth/AuthContext';

const availableSkills = [
  { id: 1, name: 'C#' }, { id: 2, name: 'React' },
  { id: 3, name: 'SQL Server' }, { id: 4, name: 'Docker' }
];

function ProfilePage() {
  const { user } = useAuth();
  const [form, setForm] = useState({ name: '', bio: '', email: '' });
  const [skills, setSkills] = useState([]);
  const [selectedSkillId, setSelectedSkillId] = useState('');
  const [preferenceType, setPreferenceType] = useState('Teach');
  const [proficiencyLevel, setProficiencyLevel] = useState('');
  const [message, setMessage] = useState('');
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (user) setForm({ name: user.name || '', bio: user.bio || '', email: user.email || '' });
  }, [user]);

  const handleChange = ({ target: { name, value } }) => setForm((prev) => ({ ...prev, [name]: value }));

  const handleAddSkill = () => {
    const skill = availableSkills.find((item) => item.id === Number(selectedSkillId));
    if (!skill) return setMessage('Choose a skill before adding it.');
    if (skills.some((item) => item.skillId === skill.id)) return setMessage('This skill has already been added.');

    setSkills((prev) => [...prev, { skillId: skill.id, name: skill.name, preferenceType, proficiencyLevel: proficiencyLevel || null }]);
    setSelectedSkillId('');
    setProficiencyLevel('');
    setMessage('');
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setSaving(true);
    setMessage('');
    try {
      const response = await apiFetch(`/users${user ? `/${user.id}` : ''}`, {
        method: user ? 'PUT' : 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(form)
      });
      if (!response.ok) throw new Error('Unable to create profile');
      const savedUser = await response.json();
      const responses = await Promise.all(skills.map((skill) => apiFetch(`/users/${savedUser.id}/skills`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ skillId: skill.skillId, preferenceType: skill.preferenceType, proficiencyLevel: skill.proficiencyLevel })
      })));
      if (responses.some((item) => !item.ok)) throw new Error('Profile was created, but one or more skills could not be saved.');
      setMessage(`Welcome, ${savedUser.name}! Your profile${skills.length ? ' and skills are' : ' is'} saved.`);
      setSkills([]);
    } catch (error) {
      setMessage(error.message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <section className="page-grid profile-layout">
      <div className="page-intro">
        <p className="eyebrow">YOUR PROFILE</p>
        <h1>Teach what you love. Learn what matters.</h1>
        <p>Build your profile, add your skills, and find the right people to exchange knowledge with.</p>
        <div className="intro-stat"><strong>{skills.length}</strong><span>skills ready to save</span></div>
      </div>

      <form className="card profile-card" onSubmit={handleSubmit}>
        <div className="card-heading"><div><h2>Set up your profile</h2><p>Tell the community a little about you.</p></div></div>
        <div className="form-grid">
          <label>Full name<input name="name" placeholder="e.g. Alex Morgan" value={form.name} onChange={handleChange} required /></label>
          <label>Email address<input name="email" type="email" placeholder="alex@example.com" value={form.email} onChange={handleChange} required /></label>
          <label className="full-width">A short bio<textarea name="bio" placeholder="What are you interested in learning or sharing?" value={form.bio} onChange={handleChange} /></label>
        </div>

        <div className="skill-builder">
          <div className="section-heading"><div><h3>Your skills</h3><p>Add what you can teach or want to learn.</p></div></div>
          <div className="form-grid skill-controls">
            <label>Skill<select value={selectedSkillId} onChange={(event) => setSelectedSkillId(event.target.value)}><option value="">Choose a skill</option>{availableSkills.map((skill) => <option key={skill.id} value={skill.id}>{skill.name}</option>)}</select></label>
            <label>I'm here to<select value={preferenceType} onChange={(event) => setPreferenceType(event.target.value)}><option value="Teach">Teach this skill</option><option value="Learn">Learn this skill</option></select></label>
            <label>Level <input value={proficiencyLevel} onChange={(event) => setProficiencyLevel(event.target.value)} placeholder="Optional" /></label>
            <button className="button secondary add-skill" type="button" onClick={handleAddSkill}>+ Add skill</button>
          </div>
          {skills.length > 0 && <ul className="skill-list">{skills.map((skill) => <li key={skill.skillId}><span><strong>{skill.name}</strong><small>{skill.preferenceType}{skill.proficiencyLevel ? ` · ${skill.proficiencyLevel}` : ''}</small></span><button type="button" className="icon-button" onClick={() => setSkills((prev) => prev.filter((item) => item.skillId !== skill.skillId))} aria-label={`Remove ${skill.name}`}>×</button></li>)}</ul>}
        </div>

        <button className="button primary submit-button" type="submit" disabled={saving}>{saving ? 'Saving profile...' : 'Save profile'}</button>
        {message && <p className={`message ${message.includes('Unable') || message.includes('could not') ? 'error' : 'success'}`}>{message}</p>}
      </form>
    </section>
  );
}

export default ProfilePage;
