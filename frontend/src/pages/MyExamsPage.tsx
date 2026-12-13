import { Link, useNavigate } from 'react-router-dom';
import { api } from '../api/services';
import { useAuth } from '../auth/AuthContext';
import { Badge, Button, Card, ErrorBanner, PageHeader, Spinner, Table, useApi, useToast } from '../components/ui';
import { examTypeLabel } from '../api/types';

export default function MyExamsPage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const toast = useToast();
  const studentId = user?.id ?? 0;

  const enrollments = useApi(() => api.students.exams(studentId), [studentId]);
  const courses = useApi(() => api.students.courses(studentId), [studentId]);

  const exams = (enrollments.data ?? []).flatMap((summary) =>
    (summary.getAllExamsDTO ?? []).map((exam) => ({ ...exam, studentId: summary.studentId, studentName: summary.name }))
  );

  const start = async (examId: number) => {
    try {
      await api.students.startExam(studentId, examId);
      toast.push('Exam started. Good luck.');
      navigate(`/my-exams/${examId}/take`);
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  return (
    <>
      <PageHeader title="My exams" subtitle="Exams assigned to you, and the courses you are enrolled in." />

      {enrollments.error && <ErrorBanner message={enrollments.error} onRetry={enrollments.reload} />}

      <Card>
        <div className="card-header">
          <div>
            <h2>Assigned exams</h2>
            <p>Start an exam to answer its questions.</p>
          </div>
        </div>

        {enrollments.loading ? (
          <Spinner />
        ) : (
          <Table
            rows={exams}
            rowKey={(exam) => `${exam.studentId}-${exam.id}`}
            empty="No exam has been assigned to you yet."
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
              {
                header: 'Type',
                render: (exam) => (
                  <Badge tone={exam.type === 2 ? 'warn' : 'brand'}>{examTypeLabel(exam.type)}</Badge>
                )
              },
              {
                header: '',
                render: (exam) => (
                  <div className="row-actions">
                    <Button size="sm" onClick={() => start(exam.id)}>
                      Start
                    </Button>
                  </div>
                )
              }
            ]}
          />
        )}
      </Card>

      <Card>
        <div className="card-header">
          <div>
            <h2>My courses</h2>
            <p>Courses you are enrolled in.</p>
          </div>
          <Link to="/courses">Browse catalogue</Link>
        </div>

        {courses.loading ? (
          <Spinner />
        ) : (
          <Table
            rows={courses.data ?? []}
            rowKey={(course) => course.id}
            empty="You are not enrolled in a course yet."
            columns={[
              {
                header: 'Course',
                render: (course) => (
                  <>
                    <span className="cell-title">{course.name}</span>
                    <span className="cell-sub">{course.description}</span>
                  </>
                )
              },
              { header: 'Hours', render: (course) => course.hours },
              { header: 'Instructor', render: (course) => course.instructor?.name ?? '—' }
            ]}
          />
        )}
      </Card>
    </>
  );
}
