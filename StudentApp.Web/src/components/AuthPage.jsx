import { useState } from 'react';
import * as authApi from '../api/authApi';
import { getErrorMessage } from '../api/errors';
import { saveSession } from '../auth/session';

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

const emptyRegistration = { name: '', dateOfBirth: '', designation: '', email: '', password: '' };

export function validateRegistration(form) {
  if (!form.name.trim()) return 'Name is required.';
  if (!form.dateOfBirth) return 'Date of birth is required.';
  if (new Date(form.dateOfBirth) >= new Date()) return 'Date of birth must be in the past.';
  if (form.designation !== 'Teacher' && form.designation !== 'Student') return 'Please choose Teacher or Student.';
  if (!EMAIL_PATTERN.test(form.email.trim())) return 'Please enter a valid email address.';
  if (form.password.length < 6) return 'Password must be at least 6 characters long.';
  return null;
}

export default function AuthPage({ onLoggedIn }) {
  const [mode, setMode] = useState('login');
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [credentials, setCredentials] = useState({ email: '', password: '' });
  const [registration, setRegistration] = useState(emptyRegistration);

  function switchMode(next) {
    setMode(next);
    setMessage('');
    setError('');
  }

  async function handleLogin(event) {
    event.preventDefault();
    setError('');
    setMessage('');

    if (!credentials.email.trim() || !credentials.password) {
      setError('Please enter your email and password.');
      return;
    }

    setBusy(true);
    try {
      const result = await authApi.login(credentials.email.trim(), credentials.password);
      const session = { token: result.token, name: result.name, email: result.email, role: result.role };
      saveSession(session);
      onLoggedIn(session);
    } catch (err) {
      setError(getErrorMessage(err, 'Login failed. Please try again.'));
      setBusy(false);
    }
  }

  async function handleRegister(event) {
    event.preventDefault();
    setError('');
    setMessage('');

    const problem = validateRegistration(registration);
    if (problem) {
      setError(problem);
      return;
    }

    setBusy(true);
    try {
      await authApi.register({
        name: registration.name.trim(),
        dateOfBirth: registration.dateOfBirth,
        designation: registration.designation,
        email: registration.email.trim(),
        password: registration.password
      });
      setCredentials({ email: registration.email.trim(), password: '' });
      setRegistration(emptyRegistration);
      setMode('login');
      setMessage('Registration successful. Please log in.');
    } catch (err) {
      setError(getErrorMessage(err, 'Registration failed. Please try again.'));
    } finally {
      setBusy(false);
    }
  }

  const setReg = (field) => (event) => setRegistration({ ...registration, [field]: event.target.value });
  const setCred = (field) => (event) => setCredentials({ ...credentials, [field]: event.target.value });

  return (
    <section className="card narrow">
      <h2>{mode === 'login' ? 'Welcome back' : 'Create your account'}</h2>
      <p className="subtitle">
        {mode === 'login' ? 'Log in to view and manage student records.' : 'Register as a Teacher or a Student.'}
      </p>

      <div className="tabs">
        <button
          type="button"
          className={`tab ${mode === 'login' ? 'active' : ''}`}
          data-testid="tab-login"
          onClick={() => switchMode('login')}
        >
          Login
        </button>
        <button
          type="button"
          className={`tab ${mode === 'register' ? 'active' : ''}`}
          data-testid="tab-register"
          onClick={() => switchMode('register')}
        >
          Register
        </button>
      </div>

      {message && <p className="alert alert-ok" data-testid="auth-message">{message}</p>}
      {error && <p className="alert alert-error" data-testid="auth-error">{error}</p>}

      {mode === 'login' ? (
        <form onSubmit={handleLogin} noValidate data-testid="login-form">
          <label htmlFor="login-email">Email</label>
          <input
            id="login-email"
            type="email"
            placeholder="you@example.com"
            data-testid="login-email"
            value={credentials.email}
            onChange={setCred('email')}
          />

          <label htmlFor="login-password">Password</label>
          <input
            id="login-password"
            type="password"
            placeholder="Your password"
            data-testid="login-password"
            value={credentials.password}
            onChange={setCred('password')}
          />

          <button className="btn btn-block" type="submit" disabled={busy} data-testid="login-submit">
            {busy ? 'Logging in...' : 'Login'}
          </button>
          <p className="subtitle">
            Demo accounts: teacher@demo.com / Teacher@123 &middot; student@demo.com / Student@123
          </p>
        </form>
      ) : (
        <form onSubmit={handleRegister} noValidate data-testid="register-form">
          <label htmlFor="reg-name">Full name</label>
          <input
            id="reg-name"
            type="text"
            maxLength={100}
            placeholder="Full name"
            data-testid="reg-name"
            value={registration.name}
            onChange={setReg('name')}
          />

          <label htmlFor="reg-dob">Date of birth</label>
          <input
            id="reg-dob"
            type="date"
            data-testid="reg-dob"
            value={registration.dateOfBirth}
            onChange={setReg('dateOfBirth')}
          />

          <label htmlFor="reg-designation">Designation</label>
          <select
            id="reg-designation"
            data-testid="reg-designation"
            value={registration.designation}
            onChange={setReg('designation')}
          >
            <option value="">-- choose --</option>
            <option value="Teacher">Teacher</option>
            <option value="Student">Student</option>
          </select>

          <label htmlFor="reg-email">Email</label>
          <input
            id="reg-email"
            type="email"
            placeholder="you@example.com"
            data-testid="reg-email"
            value={registration.email}
            onChange={setReg('email')}
          />

          <label htmlFor="reg-password">Password</label>
          <input
            id="reg-password"
            type="password"
            placeholder="Choose a password (min 6 characters)"
            data-testid="reg-password"
            value={registration.password}
            onChange={setReg('password')}
          />

          <button className="btn btn-block" type="submit" disabled={busy} data-testid="reg-submit">
            {busy ? 'Creating account...' : 'Register'}
          </button>
        </form>
      )}
    </section>
  );
}
