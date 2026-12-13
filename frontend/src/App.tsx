import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './auth/AuthContext';
import Layout from './components/Layout';
import StaffOnly from './components/StaffOnly';
import LoginPage from './pages/LoginPage';
import DashboardPage from './pages/DashboardPage';
import CoursesPage from './pages/CoursesPage';
import CourseDetailPage from './pages/CourseDetailPage';
import ExamsPage from './pages/ExamsPage';
import ExamDetailPage from './pages/ExamDetailPage';
import QuestionsPage from './pages/QuestionsPage';
import QuestionDetailPage from './pages/QuestionDetailPage';
import StudentsPage from './pages/StudentsPage';
import StudentDetailPage from './pages/StudentDetailPage';
import InstructorsPage from './pages/InstructorsPage';
import InstructorDetailPage from './pages/InstructorDetailPage';
import MyExamsPage from './pages/MyExamsPage';
import TakeExamPage from './pages/TakeExamPage';

export default function App() {
  const { user } = useAuth();

  if (!user) {
    return (
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="*" element={<Navigate to="/login" replace />} />
      </Routes>
    );
  }

  return (
    <Routes>
      <Route path="/login" element={<Navigate to="/" replace />} />
      <Route element={<Layout />}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/courses" element={<CoursesPage />} />
        <Route path="/courses/:id" element={<CourseDetailPage />} />
        <Route path="/exams" element={<StaffOnly><ExamsPage /></StaffOnly>} />
        <Route path="/exams/:id" element={<StaffOnly><ExamDetailPage /></StaffOnly>} />
        <Route path="/questions" element={<StaffOnly><QuestionsPage /></StaffOnly>} />
        <Route path="/questions/:id" element={<StaffOnly><QuestionDetailPage /></StaffOnly>} />
        <Route path="/students" element={<StaffOnly><StudentsPage /></StaffOnly>} />
        <Route path="/students/:id" element={<StaffOnly><StudentDetailPage /></StaffOnly>} />
        <Route path="/instructors" element={<StaffOnly><InstructorsPage /></StaffOnly>} />
        <Route path="/instructors/:id" element={<StaffOnly><InstructorDetailPage /></StaffOnly>} />
        <Route path="/my-exams" element={<MyExamsPage />} />
        <Route path="/my-exams/:examId/take" element={<TakeExamPage />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Route>
    </Routes>
  );
}
