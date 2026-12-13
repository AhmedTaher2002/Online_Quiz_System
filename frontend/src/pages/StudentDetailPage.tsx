import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/services';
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

export default function StudentDetailPage() {
  const { id } = useParams();
  const studentId = Number(id);
  const toast = useToast();

  const student = useApi(() => api.students.get(studentId), [studentId]);
  const courses = useApi(() => api.students.courses(studentId), [studentId]);
  const exams = useApi(() => api.students.exams(studentId), [studentId]);
  const catalogue = useApi(() => api.courses.list(), []);
  const allExams = useApi(() => api.exams.list(), []);

  const [enrolling, setEnrolling] = useState<number | null>(null);
  const [assigning, setAssigning] = useState<number | null>(null);
  const [answers, setAnswers] = useState<{ examId: number; rows: Awaited<ReturnType<typeof api.instructors.studentAnswers>> } | null>(null);

  const assignExam = async () => {
    if (!assigning) return;
    try {
      await api.instructors.assignStudentToExam(studentId, assigning);
      toast.push('Exam assigned to the student.');
      setAssigning(null);
      exams.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const enroll = async () => {
    if (!enrolling) return;
    try {
      await api.instructors.assignStudent(studentId, enrolling);
      toast.push('Student enrolled in the course.');
      setEnrolling(null);
      courses.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const loadAnswers = async (examId: number) => {
    try {
      const rows = await api.instructors.studentAnswers(studentId, examId);
      setAnswers({ examId, rows });
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const assigned = (exams.data ?? []).flatMap((summary) => summary.getAllExamsDTO ?? []);

  return (
    <>
      <PageHeader
        title={student.data?.name ?? 'Student'}
        subtitle={student.data ? `${student.data.email} · ${student.data.username}` : undefined}
        actions={<Link to="/students">Back to students</Link>}
      />

      {student.error && <ErrorBanner message={student.error} onRetry={student.reload} />}

      <div className="detail-grid">
        <div className="grid">
          <Card>
            <div className="card-header">
              <div>
                <h2>Enrolled courses</h2>
                <p>Courses this student attends.</p>
              </div>
              <Button size="sm" variant="ghost" onClick={() => setEnrolling(catalogue.data?.[0]?.id ?? null)}>
                Enroll in a course
              </Button>
            </div>

            {courses.loading ? (
              <Spinner />
            ) : (
              <Table
                rows={courses.data ?? []}
                rowKey={(course) => course.id}
                empty="This student is not enrolled in a course yet."
                columns={[
                  {
                    header: 'Course',
                    render: (course) => (
                      <Link to={`/courses/${course.id}`}>
                        <span className="cell-title">{course.name}</span>
                        <span className="cell-sub">{course.hours} hours</span>
                      </Link>
                    )
                  },
                  {
                    header: '',
                    render: (course) => (
                      <div className="row-actions">
                        <Button
                          variant="danger"
                          size="sm"
                          onClick={async () => {
                            try {
                              await api.students.unenroll(studentId, course.id);
                              toast.push('Enrollment removed.');
                              courses.reload();
                            } catch (failure) {
                              toast.push((failure as Error).message, 'error');
                            }
                          }}
                        >
                          Remove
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
                <h2>Assigned exams</h2>
                <p>Exams this student can take, and their answers.</p>
              </div>
              <Button size="sm" variant="ghost" onClick={() => setAssigning(allExams.data?.[0]?.id ?? null)}>
                Assign an exam
              </Button>
            </div>

            {exams.loading ? (
              <Spinner />
            ) : (
              <Table
                rows={assigned}
                rowKey={(exam) => exam.id}
                empty="No exam has been assigned to this student yet."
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
                  },
                  {
                    header: '',
                    render: (exam) => (
                      <div className="row-actions">
                        <Button variant="ghost" size="sm" onClick={() => loadAnswers(exam.id)}>
                          Answers
                        </Button>
                      </div>
                    )
                  }
                ]}
              />
            )}
          </Card>
        </div>

        <Card>
          <div className="card-header">
            <div>
              <h2>Account</h2>
              <p>The stored student record.</p>
            </div>
          </div>

          <dl className="meta-list">
            <div>
              <dt>Student ID</dt>
              <dd>#{student.data?.id ?? '—'}</dd>
            </div>
            <div>
              <dt>Username</dt>
              <dd>{student.data?.username ?? '—'}</dd>
            </div>
            <div>
              <dt>Email</dt>
              <dd>{student.data?.email ?? '—'}</dd>
            </div>
            <div>
              <dt>Courses</dt>
              <dd>{courses.data?.length ?? 0}</dd>
            </div>
            <div>
              <dt>Exams</dt>
              <dd>{assigned.length}</dd>
            </div>
          </dl>
        </Card>
      </div>

      <Modal
        title="Enroll in a course"
        open={enrolling !== null}
        onClose={() => setEnrolling(null)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setEnrolling(null)}>
              Cancel
            </Button>
            <Button onClick={enroll}>Enroll</Button>
          </>
        }
      >
        <Select value={enrolling ?? 0} onChange={(event) => setEnrolling(Number(event.target.value))}>
          {(catalogue.data ?? []).map((course) => (
            <option key={course.id} value={course.id}>
              {course.name}
            </option>
          ))}
        </Select>
      </Modal>

      <Modal
        title="Assign an exam"
        open={assigning !== null}
        onClose={() => setAssigning(null)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setAssigning(null)}>
              Cancel
            </Button>
            <Button onClick={assignExam}>Assign</Button>
          </>
        }
      >
        <Select value={assigning ?? 0} onChange={(event) => setAssigning(Number(event.target.value))}>
          {(allExams.data ?? []).map((exam) => (
            <option key={exam.id} value={exam.id}>
              {exam.title}
            </option>
          ))}
        </Select>
      </Modal>

      <Modal
        title="Submitted answers"
        open={answers !== null}
        onClose={() => setAnswers(null)}
      >
        {answers && answers.rows.length === 0 && <p className="confirm-text">No answer was submitted for this exam.</p>}
        {answers?.rows.map((row) => (
          <div key={row.text} className="exam-question">
            <h3>{row.text}</h3>
            {row.getChoiceByIdDTO?.map((choice) => (
              <div
                key={choice.id}
                className={`choice-row${choice.id === row.selectedChoiceId ? ' selected' : ''}`}
              >
                <span>{choice.text}</span>
                {choice.isCorrect && <Badge tone="ok">Correct</Badge>}
              </div>
            ))}
          </div>
        ))}
      </Modal>
    </>
  );
}
