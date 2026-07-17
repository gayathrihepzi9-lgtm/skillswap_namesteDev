import { NavLink, Route, Routes } from 'react-router-dom';
import ProfilePage from './pages/ProfilePage';
import DiscoverPage from './pages/DiscoverPage';
import RequestsPage from './pages/RequestsPage';
import LoginPage from './pages/LoginPage';
import { useAuth } from './auth/AuthContext';

function App() {
  const { ready, authenticated, user, error, login, logout } = useAuth();

  if (!ready) return <div className="auth-loading">Preparing your secure session…</div>;
  if (!authenticated) return <LoginPage login={login} error={error} />;

  return (
    <div className="app-shell">
      <header className="site-header">
        <NavLink to="/" className="brand" aria-label="SkillSwap home">
          <span className="brand-mark">↔</span>
          <span>Skill<span>Swap</span></span>
        </NavLink>
        <nav className="main-nav" aria-label="Main navigation">
          <NavLink to="/" end>Profile</NavLink>
          <NavLink to="/discover">Discover</NavLink>
          <NavLink to="/requests">Requests</NavLink>
        </nav>
        <div className="account-menu"><span>{user.name}</span><button onClick={logout}>Sign out</button></div>
      </header>

      <main className="page-container">
        <Routes>
          <Route path="/" element={<ProfilePage />} />
          <Route path="/discover" element={<DiscoverPage />} />
          <Route path="/requests" element={<RequestsPage />} />
        </Routes>
      </main>
    </div>
  );
}

export default App;
