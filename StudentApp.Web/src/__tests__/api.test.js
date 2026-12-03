import { getErrorMessage } from '../api/errors';
import client, { UNAUTHORIZED_EVENT, attachToken, handleUnauthorized } from '../api/client';
import { saveSession, getSession } from '../auth/session';

describe('getErrorMessage', () => {
  test('uses the message sent by the API', () => {
    const error = { response: { status: 400, data: { message: 'Marks must be between 0 and 100.' } } };

    expect(getErrorMessage(error)).toBe('Marks must be between 0 and 100.');
  });

  test('explains an expired session on 401 without a message', () => {
    expect(getErrorMessage({ response: { status: 401, data: {} } })).toMatch(/log in again/i);
  });

  test('explains missing permission on 403', () => {
    expect(getErrorMessage({ response: { status: 403, data: null } })).toMatch(/permission/i);
  });

  test('uses the fallback for other server errors', () => {
    expect(getErrorMessage({ response: { status: 500, data: {} } }, 'Fallback text')).toBe('Fallback text');
  });

  test('reports an unreachable server when there was no response', () => {
    expect(getErrorMessage({ request: {} })).toMatch(/cannot reach the server/i);
  });

  test('uses the fallback for unknown errors', () => {
    expect(getErrorMessage(new Error('boom'), 'Fallback text')).toBe('Fallback text');
  });
});

describe('Axios client', () => {
  beforeEach(() => window.localStorage.clear());

  test('is configured to call the /api base address', () => {
    expect(client.defaults.baseURL).toBe('/api');
  });

  test('adds the Bearer token when logged in', () => {
    saveSession({ token: 'my.jwt.token', name: 'n', email: 'e', role: 'Teacher' });

    const config = attachToken({ headers: {} });

    expect(config.headers.Authorization).toBe('Bearer my.jwt.token');
  });

  test('sends no Authorization header when logged out', () => {
    const config = attachToken({ headers: {} });

    expect(config.headers.Authorization).toBeUndefined();
  });

  test('a 401 on a normal call clears the session and raises the unauthorized event', async () => {
    saveSession({ token: 'old', name: 'n', email: 'e', role: 'Student' });
    const listener = jest.fn();
    window.addEventListener(UNAUTHORIZED_EVENT, listener);

    await expect(
      handleUnauthorized({ config: { url: '/students' }, response: { status: 401 } })
    ).rejects.toBeDefined();

    expect(getSession()).toBeNull();
    expect(listener).toHaveBeenCalledTimes(1);
    window.removeEventListener(UNAUTHORIZED_EVENT, listener);
  });

  test('a 401 from the login call (wrong password) does NOT clear anything', async () => {
    saveSession({ token: 'keep', name: 'n', email: 'e', role: 'Student' });

    await expect(
      handleUnauthorized({ config: { url: '/auth/login' }, response: { status: 401 } })
    ).rejects.toBeDefined();

    expect(getSession()).not.toBeNull();
  });
});
