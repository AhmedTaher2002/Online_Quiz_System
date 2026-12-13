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
import { examTypeLabel, levelLabel } from '../api/types';

export default function ExamDetailPage() {
  const { id } = useParams();
  const examId = Number(id);
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';
  const toast = useToast();

  const exam = useApi(() => api.exams.get(examId), [examId]);
  const questions = useApi(() => api.exams.questions(examId), [examId]);
  const course = useApi(
    () => (exam.data ? api.courses.get(exam.data.courseId) : Promise.resolve(null)),
    [exam.data?.courseId]
  );
  const bank = useApi(() => api.questions.list(), []);
  const [adding, setAdding] = useState<number | null>(null);
  const [busy, setBusy] = useState(false);

  const addQuestion = async () => {
    if (!adding) return;
    setBusy(true);
    try {
      await api.exams.assignQuestion(examId, adding);
      toast.push('Question added to the exam.');
      setAdding(null);
      questions.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  const evaluate = async () => {
    setBusy(true);
    try {
      await api.exams.evaluate(examId);
      toast.push('All submitted attempts were graded.');
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  return (
    <>
      <PageHeader
        title={exam.data?.title ?? 'Exam'}
        subtitle={course.data ? `${course.data.name} · ${examTypeLabel(exam.data?.type ?? 1)}` : undefined}
        actions={
          <div className="page-actions">
            <Link to="/exams">Back to exams</Link>
            {isStaff && (
              <Button size="sm" onClick={evaluate} disabled={busy}>
                Grade submissions
              </Button>
            )}
          </div>
        }
      />

      {exam.error && <ErrorBanner message={exam.error} onRetry={exam.reload} />}

      <div className="detail-grid">
        <Card>
          <div className="card-header">
            <div>
              <h2>Questions</h2>
              <p>Questions attached to this exam, in order.</p>
            </div>
            {isStaff && (
              <Button size="sm" variant="ghost" onClick={() => setAdding(bank.data?.[0]?.id ?? null)}>
                Add question
              </Button>
            )}
          </div>

          {questions.loading ? (
            <Spinner />
          ) : (
            <Table
              rows={questions.data ?? []}
              rowKey={(question) => question.id}
              empty="No question has been added to this exam yet."
              columns={[
                {
                  header: 'Question',
                  render: (question) => (
                    <Link to={`/questions/${question.id}`}>
                      <span className="cell-title">{question.text}</span>
                    </Link>
                  )
                },
                {
                  header: 'Level',
                  render: (question) => <Badge tone="neutral">{levelLabel(question.level)}</Badge>
                },
                {
                  header: '',
                  render: (question) =>
                    isStaff ? (
                      <div className="row-actions">
                        <Button
                          variant="danger"
                          size="sm"
                          onClick={async () => {
                            try {
                              await api.instructors.removeQuestionFromExam(examId, question.id);
                              toast.push('Question removed from the exam.');
                              questions.reload();
                            } catch (failure) {
                              toast.push((failure as Error).message, 'error');
                            }
                          }}
                        >
                          Remove
                        </Button>
                      </div>
                    ) : null
                }
              ]}
            />
          )}
        </Card>

        <Card>
          <div className="card-header">
            <div>
              <h2>Exam record</h2>
              <p>The stored exam details.</p>
            </div>
          </div>

          <dl className="meta-list">
            <div>
              <dt>Exam ID</dt>
              <dd>#{exam.data?.id ?? '—'}</dd>
            </div>
            <div>
              <dt>Type</dt>
              <dd>{examTypeLabel(exam.data?.type ?? 1)}</dd>
            </div>
            <div>
              <dt>Course</dt>
              <dd>{course.data?.name ?? `#${exam.data?.courseId ?? '—'}`}</dd>
            </div>
            <div>
              <dt>Questions</dt>
              <dd>{questions.data?.length ?? 0}</dd>
            </div>
          </dl>
        </Card>
      </div>

      <Modal
        title="Add a question to this exam"
        open={adding !== null}
        onClose={() => setAdding(null)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setAdding(null)}>
              Cancel
            </Button>
            <Button onClick={addQuestion} disabled={busy}>
              {busy ? 'Adding…' : 'Add question'}
            </Button>
          </>
        }
      >
        <Select value={adding ?? 0} onChange={(event) => setAdding(Number(event.target.value))}>
          {(bank.data ?? []).map((question) => (
            <option key={question.id} value={question.id}>
              {question.text}
            </option>
          ))}
        </Select>
      </Modal>
    </>
  );
}
