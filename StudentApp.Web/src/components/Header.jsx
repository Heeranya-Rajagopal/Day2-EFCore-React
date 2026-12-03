export default function Header({ session, onLogout }) {
  return (
    <header className="topbar">
      <div className="brand">
        <div className="brand-logo">S</div>
        <div>
          <h1>Student Portal</h1>
          <small>ASP.NET Core + EF Core + React</small>
        </div>
      </div>

      {session && (
        <div className="userbox">
          <span className="name" data-testid="user-name">{session.name}</span>
          <span
            className={`badge ${session.role === 'Teacher' ? 'badge-teacher' : 'badge-student'}`}
            data-testid="user-role"
          >
            {session.role}
          </span>
          <button type="button" className="btn btn-light btn-small" data-testid="logout-btn" onClick={onLogout}>
            Logout
          </button>
        </div>
      )}
    </header>
  );
}
