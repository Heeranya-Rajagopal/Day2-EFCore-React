// Keeps the logged-in user (and the JWT) in the browser's localStorage,
// so the login survives a page refresh.
export const SESSION_KEY = 'studentApp.react.session';

export function saveSession(session) {
  window.localStorage.setItem(SESSION_KEY, JSON.stringify(session));
}

export function getSession() {
  try {
    const raw = window.localStorage.getItem(SESSION_KEY);
    if (!raw) {
      return null;
    }
    const session = JSON.parse(raw);
    return session && session.token ? session : null;
  } catch {
    return null; // corrupted value - behave as logged out
  }
}

export function clearSession() {
  window.localStorage.removeItem(SESSION_KEY);
}

export function getToken() {
  const session = getSession();
  return session ? session.token : null;
}
