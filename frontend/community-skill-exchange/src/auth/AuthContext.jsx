import { createContext, useContext, useEffect, useState } from 'react';
import authClient from './keycloak';
import { apiFetch } from '../api';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [state, setState] = useState({ ready: false, authenticated: false, user: null, error: '' });

  useEffect(() => {
    const initialiseAuthentication = async () => {
      try {
        const authenticated = await authClient.init();
        if (!authenticated) {
          setState({ ready: true, authenticated: false, user: null, error: '' });
          return;
        }

        const profileResponse = await apiFetch('/auth/me');
        if (!profileResponse.ok) {
          const result = await profileResponse.json().catch(() => ({}));
          throw new Error(result.message || 'This login is not linked to an application profile.');
        }

        setState({ ready: true, authenticated: true, user: await profileResponse.json(), error: '' });
      } catch (error) {
        setState({ ready: true, authenticated: false, user: null, error: error.message || 'Unable to start authentication.' });
      }
    };

    initialiseAuthentication();
  }, []);

  const login = async (credentials = { email: 'demo@skillswap.dev', password: 'Pass123$' }) => {
    try {
      const user = await authClient.login(credentials);
      const profileResponse = await apiFetch('/auth/me');
      if (!profileResponse.ok) {
        const result = await profileResponse.json().catch(() => ({}));
        throw new Error(result.message || 'Unable to load your profile.');
      }

      const profile = await profileResponse.json();
      setState({ ready: true, authenticated: true, user: profile, error: '' });
      return user;
    } catch (error) {
      setState({ ready: true, authenticated: false, user: null, error: error.message || 'Unable to sign in.' });
      throw error;
    }
  };

  const logout = async () => {
    await authClient.logout();
    setState({ ready: true, authenticated: false, user: null, error: '' });
  };

  return <AuthContext.Provider value={{ ...state, login, logout }}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used inside AuthProvider');
  return context;
}
