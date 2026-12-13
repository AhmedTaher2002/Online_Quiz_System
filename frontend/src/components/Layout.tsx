import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

interface NavItem {
  to: string;
  label: string;
  icon: keyof typeof icons;
  staffOnly?: boolean;
}

const icons = {
  dashboard: 'M4 4h7v7H4zM13 4h7v4h-7zM13 10h7v10h-7zM4 13h7v7H4z',
  exams: 'M7 3h10a2 2 0 0 1 2 2v14l-7-3-7 3V5a2 2 0 0 1 2-2z',
  courses: 'M4 5.5A2.5 2.5 0 0 1 6.5 3H19v15H6.5A2.5 2.5 0 0 0 4 20.5z M4 20.5A2.5 2.5 0 0 1 6.5 18H19v3H6.5A2.5 2.5 0 0 1 4 20.5z',
  questions: 'M9.5 9a2.5 2.5 0 1 1 3.4 2.3c-.6.3-.9.9-.9 1.6v.6M12 17.2h.01M12 21a9 9 0 1 0 0-18 9 9 0 0 0 0 18z',
  students: 'M16 20v-1.5a4 4 0 0 0-4-4H7a4 4 0 0 0-4 4V20M9.5 10.5a3.5 3.5 0 1 0 0-7 3.5 3.5 0 0 0 0 7zM21 20v-1.5a4 4 0 0 0-3-3.9M16.5 3.7a3.5 3.5 0 0 1 0 6.6',
  instructors: 'M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM5 21v-1a5 5 0 0 1 5-5h4a5 5 0 0 1 5 5v1M17.5 3.5l1 2 2 .5-1.5 1.5.3 2-1.8-1-1.8 1 .3-2L14.5 6l2-.5z'
} as const;

function Icon({ path }: { path: string }) {
  return (
    <svg className="nav-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d={path} />
    </svg>
  );
}

const navigation: { section: string; items: NavItem[] }[] = [
  {
    section: 'Overview',
    items: [
      { to: '/', label: 'Dashboard', icon: 'dashboard' },
      { to: '/my-exams', label: 'My exams', icon: 'exams' }
    ]
  },
  {
    section: 'Teaching',
    items: [
      { to: '/courses', label: 'Courses', icon: 'courses' },
      { to: '/exams', label: 'Exams', icon: 'exams', staffOnly: true },
      { to: '/questions', label: 'Question bank', icon: 'questions', staffOnly: true },
      { to: '/students', label: 'Students', icon: 'students', staffOnly: true },
      { to: '/instructors', label: 'Instructors', icon: 'instructors', staffOnly: true }
    ]
  }
];

export default function Layout() {
  const { user, signOut } = useAuth();
  const navigate = useNavigate();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand-mark">ES</span>
          <span className="brand-text">
            Examination
            <small>System</small>
          </span>
        </div>

        <nav>
          {navigation.map((group) => {
            const items = group.items.filter((item) => !item.staffOnly || isStaff);
            if (items.length === 0) {
              return null;
            }

            return (
              <div className="nav-group" key={group.section}>
                <span className="nav-section">{group.section}</span>
                {items.map((item) => (
                  <NavLink
                    key={item.to}
                    to={item.to}
                    end={item.to === '/'}
                    className={({ isActive }) => `nav-item${isActive ? ' active' : ''}`}
                  >
                    <Icon path={icons[item.icon]} />
                    {item.label}
                  </NavLink>
                ))}
              </div>
            );
          })}
        </nav>

        <div className="sidebar-footer">
          <span>Signed in as</span>
          <strong>{user?.name}</strong>
          <span className="role-chip">{user?.role}</span>
        </div>
      </aside>

      <div className="main">
        <header className="topbar">
          <div className="topbar-title">Examination System</div>
          <div className="topbar-actions">
            <span className="user-chip">{user?.name?.charAt(0).toUpperCase()}</span>
            <button
              className="link-button"
              onClick={() => {
                signOut();
                navigate('/login', { replace: true });
              }}
            >
              Sign out
            </button>
          </div>
        </header>

        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
