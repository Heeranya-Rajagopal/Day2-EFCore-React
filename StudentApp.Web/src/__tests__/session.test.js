import { SESSION_KEY, clearSession, getSession, getToken, saveSession } from '../auth/session';

describe('session storage', () => {
  beforeEach(() => window.localStorage.clear());

  test('getSession returns null when nobody is logged in', () => {
    expect(getSession()).toBeNull();
    expect(getToken()).toBeNull();
  });

  test('saveSession then getSession returns the same user', () => {
    const session = { token: 'abc.def.ghi', name: 'Asha', email: 'a@b.com', role: 'Teacher' };
    saveSession(session);

    expect(getSession()).toEqual(session);
    expect(getToken()).toBe('abc.def.ghi');
  });

  test('clearSession removes the stored session', () => {
    saveSession({ token: 't', name: 'n', email: 'e', role: 'Student' });
    clearSession();

    expect(getSession()).toBeNull();
    expect(window.localStorage.getItem(SESSION_KEY)).toBeNull();
  });

  test('corrupted storage is treated as logged out', () => {
    window.localStorage.setItem(SESSION_KEY, '{not json');

    expect(getSession()).toBeNull();
  });

  test('a stored value without a token is treated as logged out', () => {
    window.localStorage.setItem(SESSION_KEY, JSON.stringify({ name: 'No token' }));

    expect(getSession()).toBeNull();
  });
});
