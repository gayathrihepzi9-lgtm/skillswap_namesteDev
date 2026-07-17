const TOKEN_KEY = 'skillswap.jwt';
const USER_KEY = 'skillswap.user';

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL || 'https://localhost:61645/api';

function readStoredUser() {
  try {
    return JSON.parse(localStorage.getItem(USER_KEY));
  } catch {
    return null;
  }
}

function saveSession(token, user) {
  localStorage.setItem(TOKEN_KEY, token);
  if (user) {
    localStorage.setItem(USER_KEY, JSON.stringify(user));
  } else {
    localStorage.removeItem(USER_KEY);
  }
}

function clearSession() {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(USER_KEY);
}

const authClient = {
  async init() {
    return Boolean(this.token);
  },

  async login(credentials) {
    const response = await fetch(`${apiBaseUrl}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(credentials)
    });

    const payload = await response.json().catch(() => ({}));
    if (!response.ok) {
      throw new Error(payload.message || 'Failed to sign in.');
    }

    saveSession(payload.token, payload.user);
    return payload.user;
  },

  async logout() {
    clearSession();
  },

  async updateToken() {
    return true;
  },

  get token() {
    return localStorage.getItem(TOKEN_KEY);
  },

  get user() {
    return readStoredUser();
  }
};

export default authClient;
