import authClient from './auth/keycloak';

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL || 'https://localhost:61645/api';

export async function apiFetch(path, options = {}) {
  await authClient.updateToken();
  const headers = new Headers(options.headers || {});
  const token = authClient.token;
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }
  return fetch(`${apiBaseUrl}${path}`, { ...options, headers });
}

export { apiBaseUrl };
