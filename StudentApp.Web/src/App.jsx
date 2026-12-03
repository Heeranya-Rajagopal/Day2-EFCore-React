import { useEffect, useState } from 'react';
import AuthPage from './components/AuthPage';
import Header from './components/Header';
import StudentsPage from './components/StudentsPage';
import { UNAUTHORIZED_EVENT } from './api/client';
import { clearSession, getSession } from './auth/session';

export default function App() {
  // The saved session (with the JWT) is read once when the page opens.
  const [session, setSession] = useState(() => getSession());

  // If the API rejects the token (expired), the Axios interceptor fires this event.
  useEffect(() => {
    const onUnauthorized = () => setSession(null);
    window.addEventListener(UNAUTHORIZED_EVENT, onUnauthorized);
    return () => window.removeEventListener(UNAUTHORIZED_EVENT, onUnauthorized);
  }, []);

  function handleLogout() {
    clearSession();
    setSession(null);
  }

  return (
    <>
      <Header session={session} onLogout={handleLogout} />
      <main className="container">
        {session ? <StudentsPage session={session} /> : <AuthPage onLoggedIn={setSession} />}
      </main>
      <div className="footer">Student Portal &middot; Day 2 &middot; EF Core Code First + React + Axios</div>
    </>
  );
}
