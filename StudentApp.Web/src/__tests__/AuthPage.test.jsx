import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import AuthPage, { validateRegistration } from '../components/AuthPage';
import * as authApi from '../api/authApi';
import { getSession } from '../auth/session';

jest.mock('../api/authApi');

beforeEach(() => {
  jest.clearAllMocks();
  window.localStorage.clear();
});

describe('validateRegistration', () => {
  const valid = {
    name: 'Asha',
    dateOfBirth: '2000-01-01',
    designation: 'Student',
    email: 'asha@example.com',
    password: 'secret1'
  };

  test('accepts a complete form', () => {
    expect(validateRegistration(valid)).toBeNull();
  });

  test.each([
    [{ name: '  ' }, /name/i],
    [{ dateOfBirth: '' }, /date of birth/i],
    [{ dateOfBirth: '2999-01-01' }, /past/i],
    [{ designation: '' }, /teacher or student/i],
    [{ email: 'not-an-email' }, /valid email/i],
    [{ password: '123' }, /at least 6/i]
  ])('rejects %p', (change, expected) => {
    expect(validateRegistration({ ...valid, ...change })).toMatch(expected);
  });
});

describe('AuthPage - login', () => {
  test('shows the login form first', () => {
    render(<AuthPage onLoggedIn={jest.fn()} />);

    expect(screen.getByTestId('login-form')).toBeInTheDocument();
    expect(screen.queryByTestId('register-form')).not.toBeInTheDocument();
  });

  test('asks for email and password when they are empty', async () => {
    render(<AuthPage onLoggedIn={jest.fn()} />);

    await userEvent.click(screen.getByTestId('login-submit'));

    expect(screen.getByTestId('auth-error')).toHaveTextContent(/enter your email and password/i);
    expect(authApi.login).not.toHaveBeenCalled();
  });

  test('successful login saves the JWT session and informs the app', async () => {
    authApi.login.mockResolvedValue({ token: 'a.b.c', name: 'Demo Teacher', email: 'teacher@demo.com', role: 'Teacher' });
    const onLoggedIn = jest.fn();
    render(<AuthPage onLoggedIn={onLoggedIn} />);

    await userEvent.type(screen.getByTestId('login-email'), 'teacher@demo.com');
    await userEvent.type(screen.getByTestId('login-password'), 'Teacher@123');
    await userEvent.click(screen.getByTestId('login-submit'));

    await waitFor(() => expect(onLoggedIn).toHaveBeenCalledTimes(1));
    expect(authApi.login).toHaveBeenCalledWith('teacher@demo.com', 'Teacher@123');
    expect(onLoggedIn.mock.calls[0][0]).toMatchObject({ token: 'a.b.c', role: 'Teacher' });
    expect(getSession().token).toBe('a.b.c');
  });

  test('failed login shows the API message and stores nothing', async () => {
    authApi.login.mockRejectedValue({ response: { status: 401, data: { message: 'Invalid email or password.' } } });
    const onLoggedIn = jest.fn();
    render(<AuthPage onLoggedIn={onLoggedIn} />);

    await userEvent.type(screen.getByTestId('login-email'), 'x@y.com');
    await userEvent.type(screen.getByTestId('login-password'), 'wrong');
    await userEvent.click(screen.getByTestId('login-submit'));

    expect(await screen.findByTestId('auth-error')).toHaveTextContent('Invalid email or password.');
    expect(onLoggedIn).not.toHaveBeenCalled();
    expect(getSession()).toBeNull();
  });
});

describe('AuthPage - register', () => {
  async function fillRegistration(overrides = {}) {
    const values = {
      name: 'New Student',
      dob: '2001-02-03',
      designation: 'Student',
      email: 'new@example.com',
      password: 'secret1',
      ...overrides
    };
    await userEvent.click(screen.getByTestId('tab-register'));
    await userEvent.type(screen.getByTestId('reg-name'), values.name);
    if (values.dob) await userEvent.type(screen.getByTestId('reg-dob'), values.dob);
    if (values.designation) await userEvent.selectOptions(screen.getByTestId('reg-designation'), values.designation);
    await userEvent.type(screen.getByTestId('reg-email'), values.email);
    await userEvent.type(screen.getByTestId('reg-password'), values.password);
  }

  test('the Register tab shows the registration form', async () => {
    render(<AuthPage onLoggedIn={jest.fn()} />);

    await userEvent.click(screen.getByTestId('tab-register'));

    expect(screen.getByTestId('register-form')).toBeInTheDocument();
  });

  test('blocks an invalid form without calling the API', async () => {
    render(<AuthPage onLoggedIn={jest.fn()} />);

    await fillRegistration({ password: '123' });
    await userEvent.click(screen.getByTestId('reg-submit'));

    expect(screen.getByTestId('auth-error')).toHaveTextContent(/at least 6/i);
    expect(authApi.register).not.toHaveBeenCalled();
  });

  test('successful registration returns to login with a confirmation and the email filled in', async () => {
    authApi.register.mockResolvedValue({ message: 'ok' });
    render(<AuthPage onLoggedIn={jest.fn()} />);

    await fillRegistration();
    await userEvent.click(screen.getByTestId('reg-submit'));

    expect(await screen.findByTestId('auth-message')).toHaveTextContent(/registration successful/i);
    expect(authApi.register).toHaveBeenCalledWith(
      expect.objectContaining({ name: 'New Student', designation: 'Student', email: 'new@example.com' })
    );
    expect(screen.getByTestId('login-email')).toHaveValue('new@example.com');
  });

  test('shows the API error when the email is already registered', async () => {
    authApi.register.mockRejectedValue({
      response: { status: 409, data: { message: 'An account with this email already exists.' } }
    });
    render(<AuthPage onLoggedIn={jest.fn()} />);

    await fillRegistration();
    await userEvent.click(screen.getByTestId('reg-submit'));

    expect(await screen.findByTestId('auth-error')).toHaveTextContent(/already exists/i);
  });
});
