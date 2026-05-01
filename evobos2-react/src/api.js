const BASE = '/api/evobos2';

function authHeaders() {
  const token = localStorage.getItem('evobos2_token');
  return token ? { Authorization: `Bearer ${token}` } : {};
}

export async function get(path) {
  const res = await fetch(`${BASE}${path}`, { headers: authHeaders() });
  if (res.status === 401) {
    logout();
    window.location.href = '/';
    return;
  }
  if (!res.ok) throw new Error(`API error ${res.status}`);
  return res.json();
}

export async function login(username, password) {
  const res = await fetch('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password }),
  });
  if (!res.ok) {
    const err = await res.json().catch(() => ({}));
    throw new Error(err.message || `Login failed (${res.status})`);
  }
  const data = await res.json();
  localStorage.setItem('evobos2_token', data.token);
  localStorage.setItem('evobos2_user', JSON.stringify({
    username: data.username,
    role: data.role,
    siteGroupId: data.siteGroupId ?? null,
    siteId: data.siteId ?? null,
  }));
  return data;
}

export function logout() {
  localStorage.removeItem('evobos2_token');
  localStorage.removeItem('evobos2_user');
}

export function getToken() {
  return localStorage.getItem('evobos2_token');
}

export function getCurrentUser() {
  const raw = localStorage.getItem('evobos2_user');
  return raw ? JSON.parse(raw) : null;
}
