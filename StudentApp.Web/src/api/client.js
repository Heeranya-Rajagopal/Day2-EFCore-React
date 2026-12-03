import axios from 'axios';
import { clearSession, getToken } from '../auth/session';

export const UNAUTHORIZED_EVENT = 'studentApp:unauthorized';

// One shared Axios instance: every call goes to /api on the same address that served the page.
const client = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' }
});

// Attach the JWT to every request (if the user is logged in).
export function attachToken(config) {
  const token = getToken();
  if (token) {
    config.headers = config.headers || {};
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
}

// If the API says the token is no longer valid, forget the session and tell the app.
export function handleUnauthorized(error) {
  const isAuthCall = error && error.config && /\/auth\//.test(error.config.url || '');
  if (error && error.response && error.response.status === 401 && !isAuthCall) {
    clearSession();
    window.dispatchEvent(new Event(UNAUTHORIZED_EVENT));
  }
  return Promise.reject(error);
}

client.interceptors.request.use(attachToken);
client.interceptors.response.use((response) => response, handleUnauthorized);

export default client;
