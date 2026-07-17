function LoginPage({ login, error }) {
  const demoAccounts = ['demo@skillswap.dev', 'aisha@skillswap.dev', 'daniel@skillswap.dev', 'mina@skillswap.dev', 'sara@skillswap.dev', 'omar@skillswap.dev'];

  const handleDemoLogin = (email) => login({ email, password: 'Pass123$' });

  return (
    <main className="login-page">
      <section className="login-card card">
        <div className="brand login-brand"><span className="brand-mark">↔</span><span>Skill<span>Swap</span></span></div>
        <p className="eyebrow">COMMUNITY SKILL EXCHANGE</p>
        <h1>Share what you know.</h1>
        <p>Sign in to discover people, request skill exchanges, and manage your learning journey.</p>
        {error && <p className="message error">{error}</p>}
        <button className="button primary login-button" onClick={() => handleDemoLogin('demo@skillswap.dev')}>Continue as demo judge</button>
        <div className="demo-credentials">
          <strong>Demo accounts</strong>
          <span>{demoAccounts.join(', ')}</span>
          <code>Password: Pass123$</code>
          <small>Choose any one of the accounts above to sign in.</small>
        </div>
        <div className="account-list">
          {demoAccounts.map((email) => (
            <button key={email} className="button secondary" onClick={() => handleDemoLogin(email)}>{email}</button>
          ))}
        </div>
      </section>
    </main>
  );
}

export default LoginPage;
