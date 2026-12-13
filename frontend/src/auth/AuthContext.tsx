import { createContext, useCallback, useContext, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { api } from '../api/services';
import { TOKEN_KEY } from '../api/client';
import type { Role, SessionUser } from '../api/types';

interface AuthState {
  user: SessionUser | null;
  token: string | null;
  signIn: (emailOrUsername: string, password: string) => Promise<void>;
  signOut: () => void;
}

const AuthContext = createContext<AuthState | undefined>(undefined);

interface TokenPayload {
  nameid?: string;
  unique_name?: string;
  role?: string;
  exp?: number;
}

function decodeToken(token: string): SessionUser | null {
  try {
    const payload = token.split('.')[1];
    const json = JSON.parse(decodeURIComponent(escape(atob(payload.replace(/-/g, '+').replace(/_/g, '/')))));
    const claims = json as TokenPayload;

    if (claims.exp && claims.exp * 1000 < Date.now()) {
      return null;
    }

    return {
      id: Number(claims.nameid ?? 0),
      name: claims.unique_name ?? 'Signed in',
      role: (claims.role as Role) ?? 'Student'
    };
  } catch {
    return null;
  }
}

function readStoredSession(): { user: SessionUser | null; token: string | null } {
  const token = localStorage.getItem(TOKEN_KEY);
  if (!token) {
    return { user: null, token: null };
  }

  const user = decodeToken(token);
  if (!user) {
    localStorage.removeItem(TOKEN_KEY);
    return { user: null, token: null };
  }

  return { user, token };
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const initial = readStoredSession();
  const [user, setUser] = useState<SessionUser | null>(initial.user);
  const [token, setToken] = useState<string | null>(initial.token);

  const signIn = useCallback(async (emailOrUsername: string, password: string) => {
    const issued = await api.auth.login(emailOrUsername, password);
    const signedIn = decodeToken(issued);

    if (!signedIn) {
      throw new Error('The sign-in response did not contain a usable token.');
    }

    localStorage.setItem(TOKEN_KEY, issued);
    setToken(issued);
    setUser(signedIn);
  }, []);

  const signOut = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    setToken(null);
    setUser(null);
  }, []);

  const value = useMemo(() => ({ user, token, signIn, signOut }), [user, token, signIn, signOut]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthState {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used inside AuthProvider');
  }
  return context;
}
