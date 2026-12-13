import { useState } from 'react';
import { Link } from 'react-router-dom';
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
  Select,
  Spinner,
  Table,
  TextArea,
  useApi,
  useToast
} from '../components/ui';
import { levelLabel, type Question } from '../api/types';

export default function QuestionsPage() {
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';
  const toast = useToast();

  const questions = useApi(() => api.questions.list(), []);
  const instructors = useApi(() => api.instructors.list(), []);
  const [search, setSearch] = useState('');
  const [level, setLevel] = useState(0);
  const [form, setForm] = useState({ text: '', level: 1, instructorId: 0 });
  const [editing, setEditing] = useState<Question | null>(null);
  const [open, setOpen] = useState(false);
  const [removing, setRemoving] = useState<Question | null>(null);
  const [busy, setBusy] = useState(false);

  const openCreate = () => {
    setEditing(null);
    setForm({ text: '', level: 1, instructorId: instructors.data?.[0]?.id ?? 0 });
    setOpen(true);
  };

  const openEdit = (question: Question) => {
    setEditing(question);
    setForm({ text: question.text, level: question.level, instructorId: 0 });
    setOpen(true);
  };

  const save = async () => {
    setBusy(true);
    try {
      if (editing) {
        await api.questions.update(editing.id, { text: form.text, level: form.level });
        toast.push('Question updated.');
      } else {
        await api.questions.create(form);
        toast.push('Question created.');
      }
      setOpen(false);
      questions.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  const remove = async () => {
    if (!removing) return;
    try {
      await api.questions.remove(removing.id);
      toast.push('Question deleted.');
      setRemoving(null);
      questions.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const rows = (questions.data ?? []).filter((question) => {
    const matchesText = question.text.toLowerCase().includes(search.toLowerCase());
    const matchesLevel = level === 0 || question.level === level;
    return matchesText && matchesLevel;
  });

  return (
    <>
      <PageHeader
        title="Question bank"
        subtitle="Every question, its difficulty, and the choices that go with it."
        actions={isStaff ? <Button onClick={openCreate}>New question</Button> : undefined}
      />

      {questions.error && <ErrorBanner message={questions.error} onRetry={questions.reload} />}

      <Card>
        <div className="card-header">
          <div className="toolbar">
            <Input
              placeholder="Search questions"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />
            <Select value={level} onChange={(event) => setLevel(Number(event.target.value))}>
              <option value={0}>All levels</option>
              <option value={1}>Simple</option>
              <option value={2}>Medium</option>
              <option value={3}>Hard</option>
            </Select>
          </div>
          <span className="cell-sub">{rows.length} shown</span>
        </div>

        {questions.loading ? (
          <Spinner />
        ) : (
          <Table
            rows={rows}
            rowKey={(question) => question.id}
            empty="No question matches this filter."
            columns={[
              {
                header: 'Question',
                render: (question) => (
                  <Link to={`/questions/${question.id}`}>
                    <span className="cell-title">{question.text}</span>
                    <span className="cell-sub">Question #{question.id}</span>
                  </Link>
                )
              },
              {
                header: 'Level',
                render: (question) => (
                  <Badge tone={question.level === 3 ? 'warn' : question.level === 2 ? 'brand' : 'neutral'}>
                    {levelLabel(question.level)}
                  </Badge>
                )
              },
              {
                header: '',
                render: (question) =>
                  isStaff ? (
                    <div className="row-actions">
                      <Button variant="ghost" size="sm" onClick={() => openEdit(question)}>
                        Edit
                      </Button>
                      <Button variant="danger" size="sm" onClick={() => setRemoving(question)}>
                        Delete
                      </Button>
                    </div>
                  ) : (
                    <div className="row-actions">
                      <Link to={`/questions/${question.id}`}>Open</Link>
                    </div>
                  )
              }
            ]}
          />
        )}
      </Card>

      <Modal
        title={editing ? 'Edit question' : 'New question'}
        open={open}
        onClose={() => setOpen(false)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button onClick={save} disabled={busy}>
              {busy ? 'Saving…' : 'Save question'}
            </Button>
          </>
        }
      >
        <Field label="Question text">
          <TextArea value={form.text} onChange={(event) => setForm({ ...form, text: event.target.value })} />
        </Field>
        <Field label="Level">
          <Select value={form.level} onChange={(event) => setForm({ ...form, level: Number(event.target.value) })}>
            <option value={1}>Simple</option>
            <option value={2}>Medium</option>
            <option value={3}>Hard</option>
          </Select>
        </Field>
        {!editing && (
          <Field label="Instructor">
            <Select
              value={form.instructorId}
              onChange={(event) => setForm({ ...form, instructorId: Number(event.target.value) })}
            >
              <option value={0}>Select an instructor</option>
              {(instructors.data ?? []).map((instructor) => (
                <option key={instructor.id} value={instructor.id}>
                  {instructor.name}
                </option>
              ))}
            </Select>
          </Field>
        )}
      </Modal>

      <Confirm
        open={removing !== null}
        title="Delete question"
        message={`Delete this question and its choices: "${removing?.text ?? ''}"`}
        onConfirm={remove}
        onCancel={() => setRemoving(null)}
      />
    </>
  );
}
