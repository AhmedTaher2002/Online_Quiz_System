import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/services';
import { useAuth } from '../auth/AuthContext';
import {
  Badge,
  Button,
  Card,
  Confirm,
  ErrorBanner,
  Field,
  Input,
  Modal,
  PageHeader,
  Spinner,
  Table,
  useApi,
  useToast
} from '../components/ui';
import { levelLabel, type Choice } from '../api/types';

export default function QuestionDetailPage() {
  const { id } = useParams();
  const questionId = Number(id);
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';
  const toast = useToast();

  const question = useApi(() => api.questions.get(questionId), [questionId]);
  const choices = useApi(() => api.choices.byQuestion(questionId), [questionId]);
  const [form, setForm] = useState({ text: '', isCorrect: false });
  const [editing, setEditing] = useState<Choice | null>(null);
  const [open, setOpen] = useState(false);
  const [removing, setRemoving] = useState<Choice | null>(null);
  const [busy, setBusy] = useState(false);

  const openCreate = () => {
    setEditing(null);
    setForm({ text: '', isCorrect: false });
    setOpen(true);
  };

  const openEdit = (choice: Choice) => {
    setEditing(choice);
    setForm({ text: choice.text, isCorrect: choice.isCorrect });
    setOpen(true);
  };

  const save = async () => {
    setBusy(true);
    try {
      if (editing) {
        await api.choices.update(editing.id, {
          text: form.text,
          isCorrect: form.isCorrect,
          questionId
        });
        toast.push('Choice updated.');
      } else {
        await api.choices.create({ text: form.text, isCorrect: form.isCorrect, questionId });
        toast.push('Choice added.');
      }
      setOpen(false);
      choices.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  const remove = async () => {
    if (!removing) return;
    try {
      await api.choices.remove(removing.id);
      toast.push('Choice deleted.');
      setRemoving(null);
      choices.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const correct = (choices.data ?? []).filter((choice) => choice.isCorrect).length;

  return (
    <>
      <PageHeader
        title={question.data?.text ?? 'Question'}
        subtitle={question.data ? `${levelLabel(question.data.level)} · question #${question.data.id}` : undefined}
        actions={<Link to="/questions">Back to the question bank</Link>}
      />

      {question.error && <ErrorBanner message={question.error} onRetry={question.reload} />}

      <div className="detail-grid">
        <Card>
          <div className="card-header">
            <div>
              <h2>Choices</h2>
              <p>Exactly one choice should be marked as the correct answer.</p>
            </div>
            {isStaff && (
              <Button size="sm" variant="ghost" onClick={openCreate}>
                Add choice
              </Button>
            )}
          </div>

          {choices.loading ? (
            <Spinner />
          ) : (
            <Table
              rows={choices.data ?? []}
              rowKey={(choice) => choice.id}
              empty="This question has no choices yet."
              columns={[
                { header: 'Choice', render: (choice) => <span className="cell-title">{choice.text}</span> },
                {
                  header: 'Answer',
                  render: (choice) =>
                    choice.isCorrect ? <Badge tone="ok">Correct</Badge> : <Badge tone="neutral">Distractor</Badge>
                },
                {
                  header: '',
                  render: (choice) =>
                    isStaff ? (
                      <div className="row-actions">
                        <Button variant="ghost" size="sm" onClick={() => openEdit(choice)}>
                          Edit
                        </Button>
                        <Button variant="danger" size="sm" onClick={() => setRemoving(choice)}>
                          Delete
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
              <h2>Question record</h2>
              <p>How this question is stored.</p>
            </div>
          </div>

          <dl className="meta-list">
            <div>
              <dt>Question ID</dt>
              <dd>#{question.data?.id ?? '—'}</dd>
            </div>
            <div>
              <dt>Level</dt>
              <dd>{levelLabel(question.data?.level ?? 1)}</dd>
            </div>
            <div>
              <dt>Choices</dt>
              <dd>{choices.data?.length ?? 0}</dd>
            </div>
            <div>
              <dt>Correct answers</dt>
              <dd>{correct}</dd>
            </div>
          </dl>

          {correct !== 1 && (
            <div className="banner banner-info" style={{ marginTop: 16 }}>
              {correct === 0
                ? 'No choice is marked correct yet, so this question cannot score points.'
                : 'More than one choice is marked correct; the score will count every match.'}
            </div>
          )}
        </Card>
      </div>

      <Modal
        title={editing ? 'Edit choice' : 'Add a choice'}
        open={open}
        onClose={() => setOpen(false)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button onClick={save} disabled={busy}>
              {busy ? 'Saving…' : 'Save choice'}
            </Button>
          </>
        }
      >
        <Field label="Choice text">
          <Input value={form.text} onChange={(event) => setForm({ ...form, text: event.target.value })} />
        </Field>
        <label className="checkbox-row">
          <input
            type="checkbox"
            checked={form.isCorrect}
            onChange={(event) => setForm({ ...form, isCorrect: event.target.checked })}
          />
          This is the correct answer
        </label>
      </Modal>

      <Confirm
        open={removing !== null}
        title="Delete choice"
        message={`Delete the choice "${removing?.text ?? ''}"?`}
        onConfirm={remove}
        onCancel={() => setRemoving(null)}
      />
    </>
  );
}
