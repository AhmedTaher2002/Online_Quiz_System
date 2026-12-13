import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { Button, Field, Input } from '../components/ui';

export default function LoginPage() {
  const { signIn } = useAuth();
  const navigate = useNavigate();
  const [emailOrUsername, setEmailOrUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const submit = async (event: React.FormEvent) => {
    event.preventDefault();
    setBusy(true);
    setError(null);

    try {
      await signIn(emailOrUsername.trim(), password);
      navigate('/', { replace: true });
    } catch (failure) {
      setError((failure as Error).message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="login-page">
      <aside className="login-aside">
        <div className="brand">
          <span className="brand-mark">ES</span>
          <span className="brand-text">
            Examination
            <small>System</small>
          </span>
        </div>

        <div>
          <h1>One place for courses, exams and results.</h1>
          <p>
            Instructors build the question bank, assemble quizzes and finals, and grade in one click.
            Students see their courses, take their exams and read their answers afterwards.
          </p>
        </div>

        <ul className="login-points">
          <li>Question bank with four choices and a correct answer</li>
          <li>Quizzes and finals with a duration and automatic scoring</li>
          <li>Course rosters, enrollments and per-student results</li>
        </ul>
      </aside>

      <section className="login-panel">
        <form className="login-card" onSubmit={submit}>
          <h2>Sign in</h2>
          <p>Use the email or username on your account.</p>

          <Field label="Email or username">
            <Input
              value={emailOrUsername}
              onChange={(event) => setEmailOrUsername(event.target.value)}
              placeholder="staff"
              autoComplete="username"
              required
            />
          </Field>

          <Field label="Password">
            <Input
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Enter your password"
              autoComplete="current-password"
              required
            />
          </Field>

          {error && <div className="banner banner-error">{error}</div>}

          <div style={{ marginTop: 18 }}>
            <Button type="submit" disabled={busy}>
              {busy ? 'Signing in…' : 'Sign in'}
            </Button>
          </div>

          <div className="login-demo">
            Demo accounts (created by the development seed):
            <br />
            admin <code>admin</code> · staff <code>staff</code> · student <code>student</code>
            <br />
            password <code>Passw0rd!</code> for all three
          </div>
        </form>
      </section>
    </div>
  );
}
