import { Link } from 'react-router-dom';
import { api } from '../api/services';
import { useAuth } from '../auth/AuthContext';
import { Card, PageHeader, Spinner, Table, useApi } from '../components/ui';
import { examTypeLabel } from '../api/types';

export default function DashboardPage() {
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';

  const courses = useApi(() => api.courses.list(), []);
  const exams = useApi(() => api.exams.list(), []);
  const questions = useApi(() => api.questions.list(), []);
  const students = useApi(() => api.students.list(), []);
  const instructors = useApi(() => api.instructors.list(), []);

  const loading = courses.loading || exams.loading || questions.loading;

  return (
    <>
      <PageHeader
        title={`Welcome back, ${user?.name?.split(' ')[0] ?? 'there'}`}
        subtitle={isStaff ? 'Your teaching workspace at a glance.' : 'Your courses and exams at a glance.'}
      />

      <div className="grid grid-4">
        <div className="stat">
          <span>Courses</span>
          <strong>{courses.data?.length ?? 0}</strong>
          <div className="stat-foot">Active course catalogue</div>
        </div>
        <div className="stat">
          <span>Exams</span>
          <strong>{exams.data?.length ?? 0}</strong>
          <div className="stat-foot">Quizzes and finals</div>
        </div>
        <div className="stat">
          <span>Questions</span>
          <strong>{questions.data?.length ?? 0}</strong>
          <div className="stat-foot">Across all instructors</div>
        </div>
        <div className="stat">
          <span>{isStaff ? 'Students' : 'Instructors'}</span>
          <strong>{isStaff ? students.data?.length ?? 0 : instructors.data?.length ?? 0}</strong>
          <div className="stat-foot">{isStaff ? 'Enrolled learners' : 'Teaching staff'}</div>
        </div>
      </div>

      <div className="grid grid-2">
        <Card>
          <div className="card-header">
            <div>
              <h2>Latest exams</h2>
              <p>The five most recent exams in the catalogue.</p>
            </div>
            <Link to="/exams">Open exams</Link>
          </div>

          {loading ? (
            <Spinner />
          ) : (
            <Table
              rows={(exams.data ?? []).slice(0, 5)}
              rowKey={(exam) => exam.id}
              empty="No exams yet."
              columns={[
                {
                  header: 'Exam',
                  render: (exam) => (
                    <>
                      <span className="cell-title">{exam.title}</span>
                      <span className="cell-sub">Course #{exam.courseId}</span>
                    </>
                  )
                },
                { header: 'Type', render: (exam) => examTypeLabel(exam.type) }
              ]}
            />
          )}
        </Card>

        <Card>
          <div className="card-header">
            <div>
              <h2>Courses</h2>
              <p>Who teaches what.</p>
            </div>
            <Link to="/courses">Open courses</Link>
          </div>

          {courses.loading ? (
            <Spinner />
          ) : (
            <Table
              rows={(courses.data ?? []).slice(0, 5)}
              rowKey={(course) => course.id}
              empty="No courses yet."
              columns={[
                {
                  header: 'Course',
                  render: (course) => (
                    <>
                      <span className="cell-title">{course.name}</span>
                      <span className="cell-sub">{course.hours} hours</span>
                    </>
                  )
                },
                { header: 'Instructor', render: (course) => course.instructor?.name ?? '—' }
              ]}
            />
          )}
        </Card>
      </div>
    </>
  );
}
