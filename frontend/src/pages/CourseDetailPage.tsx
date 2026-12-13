import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/services';
import { useAuth } from '../auth/AuthContext';
import {
  Badge,
  Button,
  Card,
  ErrorBanner,
  Modal,
  PageHeader,
  Select,
  Spinner,
  Table,
  useApi,
  useToast
} from '../components/ui';
import { examTypeLabel } from '../api/types';

export default function CourseDetailPage() {
  const { id } = useParams();
  const courseId = Number(id);
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';
  const toast = useToast();

  const course = useApi(() => api.courses.get(courseId), [courseId]);
  const exams = useApi(() => api.courses.exams(courseId), [courseId]);
  const roster = useApi(() => api.courses.students(courseId), [courseId]);
  const instructors = useApi(() => (isStaff ? api.instructors.list() : Promise.resolve([])), [isStaff]);
  const allExams = useApi(() => api.exams.list(), []);
  const students = useApi(() => api.students.list(), []);

  const [assignInstructor, setAssignInstructor] = useState<number | null>(null);
  const [assignExam, setAssignExam] = useState<number | null>(null);

  const submitInstructor = async () => {
    if (!assignInstructor) return;
    try {
      await api.courses.assignInstructor(courseId, assignInstructor);
      toast.push('Instructor assigned.');
      setAssignInstructor(null);
      course.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const submitExam = async () => {
    if (!assignExam) return;
    try {
      await api.courses.assignExam(courseId, assignExam);
      toast.push('Exam moved to this course.');
      setAssignExam(null);
      exams.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  return (
    <>
      <PageHeader
        title={course.data?.name ?? 'Course'}
        subtitle={course.data?.description}
        actions={<Link to="/courses">Back to courses</Link>}
      />

      {course.error && <ErrorBanner message={course.error} onRetry={course.reload} />}

      <div className="detail-grid">
        <div className="grid">
          <Card>
            <div className="card-header">
              <div>
                <h2>Exams in this course</h2>
                <p>Quizzes and finals attached to the course.</p>
              </div>
              {isStaff && <Button size="sm" variant="ghost" onClick={() => setAssignExam(allExams.data?.[0]?.id ?? null)}>Move an exam here</Button>}
            </div>

            {exams.loading ? (
              <Spinner />
            ) : (
              <Table
                rows={exams.data ?? []}
                rowKey={(exam) => exam.id}
                empty="No exam is attached to this course yet."
                columns={[
                  {
                    header: 'Exam',
                    render: (exam) => (
                      <Link to={`/exams/${exam.id}`}>
                        <span className="cell-title">{exam.title}</span>
                      </Link>
                    )
                  },
                  {
                    header: 'Type',
                    render: (exam) => (
                      <Badge tone={exam.type === 2 ? 'warn' : 'brand'}>{examTypeLabel(exam.type)}</Badge>
                    )
                  }
                ]}
              />
            )}
          </Card>

          <Card>
            <div className="card-header">
              <div>
                <h2>Roster</h2>
                <p>Students enrolled in this course.</p>
              </div>
            </div>

            {roster.loading ? (
              <Spinner />
            ) : (
              <Table
                rows={roster.data ?? []}
                rowKey={(entry) => entry.studentId}
                empty="No student is enrolled yet."
                columns={[
                  {
                    header: 'Student',
                    render: (entry) => {
                      const student = students.data?.find((candidate) => candidate.id === entry.studentId);
                      return (
                        <Link to={`/students/${entry.studentId}`}>
                          <span className="cell-title">{student?.name ?? `Student #${entry.studentId}`}</span>
                          {student && <span className="cell-sub">{student.email}</span>}
                        </Link>
                      );
                    }
                  }
                ]}
              />
            )}
          </Card>
        </div>

        <Card>
          <div className="card-header">
            <div>
              <h2>Details</h2>
              <p>The course record.</p>
            </div>
          </div>

          <dl className="meta-list">
            <div>
              <dt>Course ID</dt>
              <dd>#{course.data?.id ?? '—'}</dd>
            </div>
            <div>
              <dt>Instructor</dt>
              <dd>{course.data?.instructor?.name ?? '—'}</dd>
            </div>
            <div>
              <dt>Hours</dt>
              <dd>{course.data?.hours ?? '—'}</dd>
            </div>
            <div>
              <dt>Exams</dt>
              <dd>{exams.data?.length ?? 0}</dd>
            </div>
            <div>
              <dt>Students</dt>
              <dd>{roster.data?.length ?? 0}</dd>
            </div>
          </dl>

          {isStaff && (
            <div style={{ marginTop: 18 }}>
              <Button variant="ghost" size="sm" onClick={() => setAssignInstructor(instructors.data?.[0]?.id ?? null)}>
                Change instructor
              </Button>
            </div>
          )}
        </Card>
      </div>

      <Modal
        title="Assign instructor"
        open={assignInstructor !== null}
        onClose={() => setAssignInstructor(null)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setAssignInstructor(null)}>
              Cancel
            </Button>
            <Button onClick={submitInstructor}>Assign</Button>
          </>
        }
      >
        <Select
          value={assignInstructor ?? 0}
          onChange={(event) => setAssignInstructor(Number(event.target.value))}
        >
          {(instructors.data ?? []).map((instructor) => (
            <option key={instructor.id} value={instructor.id}>
              {instructor.name}
            </option>
          ))}
        </Select>
      </Modal>

      <Modal
        title="Move an exam into this course"
        open={assignExam !== null}
        onClose={() => setAssignExam(null)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setAssignExam(null)}>
              Cancel
            </Button>
            <Button onClick={submitExam}>Move exam</Button>
          </>
        }
      >
        <Select value={assignExam ?? 0} onChange={(event) => setAssignExam(Number(event.target.value))}>
          {(allExams.data ?? []).map((exam) => (
            <option key={exam.id} value={exam.id}>
              {exam.title}
            </option>
          ))}
        </Select>
      </Modal>
    </>
  );
}
