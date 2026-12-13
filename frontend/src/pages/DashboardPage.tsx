import { Link } from 'react-router-dom';
import { api } from '../api/services';
import { useAuth } from '../auth/AuthContext';
import { Card, PageHeader, Spinner, Table, useApi } from '../components/ui';
import { examTypeLabel } from '../api/types';

export default function DashboardPage() {
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';

  const studentId = user?.id ?? 0;
  const courses = useApi(() => api.courses.list(), []);
  const exams = useApi(() => (isStaff ? api.exams.list() : Promise.resolve([])), [isStaff]);
  const questions = useApi(() => (isStaff ? api.questions.list() : Promise.resolve([])), [isStaff]);
  const students = useApi(() => (isStaff ? api.students.list() : Promise.resolve([])), [isStaff]);
  const myExams = useApi(() => (isStaff ? Promise.resolve([]) : api.students.exams(studentId)), [isStaff, studentId]);
  const myCourses = useApi(() => (isStaff ? Promise.resolve([]) : api.students.courses(studentId)), [isStaff, studentId]);

  const assigned = (myExams.data ?? []).flatMap((summary) => summary.getAllExamsDTO ?? []);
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
          <strong>{isStaff ? exams.data?.length ?? 0 : assigned.length}</strong>
          <div className="stat-foot">{isStaff ? 'Quizzes and finals' : 'Assigned to you'}</div>
        </div>
        <div className="stat">
          <span>{isStaff ? 'Questions' : 'My courses'}</span>
          <strong>{isStaff ? questions.data?.length ?? 0 : myCourses.data?.length ?? 0}</strong>
          <div className="stat-foot">{isStaff ? 'Across all instructors' : 'Courses you attend'}</div>
        </div>
        <div className="stat">
          <span>{isStaff ? 'Students' : 'Instructors'}</span>
          <strong>{isStaff ? students.data?.length ?? 0 : courses.data?.filter((course) => course.instructor).length ?? 0}</strong>
          <div className="stat-foot">{isStaff ? 'Enrolled learners' : 'Teaching your courses'}</div>
        </div>
      </div>

      <div className="grid grid-2">
        <Card>
          <div className="card-header">
            <div>
              <h2>{isStaff ? 'Latest exams' : 'My exams'}</h2>
              <p>{isStaff ? 'The five most recent exams in the catalogue.' : 'Exams waiting for you.'}</p>
            </div>
            <Link to={isStaff ? '/exams' : '/my-exams'}>{isStaff ? 'Open exams' : 'Open my exams'}</Link>
          </div>

          {loading ? (
            <Spinner />
          ) : (
            <Table
              rows={(isStaff ? exams.data ?? [] : assigned).slice(0, 5)}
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
