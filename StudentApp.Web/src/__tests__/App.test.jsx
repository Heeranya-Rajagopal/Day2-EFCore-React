import { render, screen, waitFor, act } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import App from '../App';
import * as studentApi from '../api/studentApi';
import { UNAUTHORIZED_EVENT } from '../api/client';
import { getSession, saveSession } from '../auth/session';

jest.mock('../api/authApi');
jest.mock('../api/studentApi');

beforeEach(() => {
  jest.clearAllMocks();
  window.localStorage.clear();
  studentApi.getStudents.mockResolvedValue([{ id: 1, name: 'Asha Raman', course: 'Data Science', marks: 92 }]);
});

test('logged-out visitors see the login page and no logout button', () => {
  render(<App />);

  expect(screen.getByTestId('login-form')).toBeInTheDocument();
  expect(screen.queryByTestId('logout-btn')).not.toBeInTheDocument();
});

test('a saved session is restored on load (survives a refresh)', async () => {
  saveSession({ token: 'a.b.c', name: 'Demo Teacher', email: 'teacher@demo.com', role: 'Teacher' });

  render(<App />);

  expect(screen.getByTestId('user-role')).toHaveTextContent('Teacher');
  expect(await screen.findAllByTestId('student-row')).toHaveLength(1);
});

test('Student sessions get the read-only page', async () => {
  saveSession({ token: 'a.b.c', name: 'Demo Student', email: 'student@demo.com', role: 'Student' });

  render(<App />);

  expect(await screen.findByTestId('readonly-notice')).toBeInTheDocument();
});

test('logout clears the session and returns to the login page', async () => {
  saveSession({ token: 'a.b.c', name: 'Demo Teacher', email: 'teacher@demo.com', role: 'Teacher' });
  render(<App />);
  await screen.findAllByTestId('student-row');

  await userEvent.click(screen.getByTestId('logout-btn'));

  expect(screen.getByTestId('login-form')).toBeInTheDocument();
  expect(getSession()).toBeNull();
});

test('an expired token (unauthorized event) sends the user back to login', async () => {
  saveSession({ token: 'expired', name: 'Demo Teacher', email: 'teacher@demo.com', role: 'Teacher' });
  render(<App />);
  await screen.findAllByTestId('student-row');

  act(() => {
    window.dispatchEvent(new Event(UNAUTHORIZED_EVENT));
  });

  await waitFor(() => expect(screen.getByTestId('login-form')).toBeInTheDocument());
});
