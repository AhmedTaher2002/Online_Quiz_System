import { Navigate } from 'react-router-dom';
import type { ReactNode } from 'react';
import { useAuth } from '../auth/AuthContext';

/** Routes that manage people and content are for instructors and admins. */
export default function StaffOnly({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';

  return isStaff ? <>{children}</> : <Navigate to="/" replace />;
}
