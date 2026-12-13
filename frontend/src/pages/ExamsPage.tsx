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
  useApi,
  useToast
} from '../components/ui';
import { examTypeLabel, type Exam } from '../api/types';

const emptyForm = { title: '', type: 1, courseId: 0, numberOfQuestions: 5 };

export default function ExamsPage() {
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';
  const toast = useToast();

  const exams = useApi(() => api.exams.list(), []);
  const courses = useApi(() => api.courses.list(), []);
  const [search, setSearch] = useState('');
  const [typeFilter, setTypeFilter] = useState(0);
  const [form, setForm] = useState(emptyForm);
  const [editing, setEditing] = useState<Exam | null>(null);
  const [open, setOpen] = useState(false);
  const [removing, setRemoving] = useState<Exam | null>(null);
  const [busy, setBusy] = useState(false);

  const openCreate = () => {
    setEditing(null);
    setForm({ ...emptyForm, courseId: courses.data?.[0]?.id ?? 0 });
    setOpen(true);
  };

  const openEdit = (exam: Exam) => {
    setEditing(exam);
    setForm({ title: exam.title, type: exam.type, courseId: exam.courseId, numberOfQuestions: 0 });
    setOpen(true);
  };

  const save = async () => {
    setBusy(true);
    try {
      if (editing) {
        await api.exams.update(editing.id, {
          title: form.title,
          type: form.type,
          courseId: form.courseId,
          numberOfQuestions: form.numberOfQuestions
        });
        toast.push('Exam updated.');
      } else {
        await api.exams.create(form);
        toast.push('Exam created.');
      }
      setOpen(false);
      exams.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  const remove = async () => {
    if (!removing) return;
    try {
      await api.exams.remove(removing.id);
      toast.push('Exam deleted.');
      setRemoving(null);
      exams.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const rows = (exams.data ?? []).filter((exam) => {
    const matchesText = exam.title.toLowerCase().includes(search.toLowerCase());
    const matchesType = typeFilter === 0 || exam.type === typeFilter;
    return matchesText && matchesType;
  });

  return (
    <>
      <PageHeader
        title="Exams"
        subtitle="Quizzes and finals, the course they belong to and their questions."
        actions={isStaff ? <Button onClick={openCreate}>New exam</Button> : undefined}
      />

      {exams.error && <ErrorBanner message={exams.error} onRetry={exams.reload} />}

      <Card>
        <div className="card-header">
          <div className="toolbar">
            <Input
              placeholder="Search exams"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />
            <Select value={typeFilter} onChange={(event) => setTypeFilter(Number(event.target.value))}>
              <option value={0}>All types</option>
              <option value={1}>Quiz</option>
              <option value={2}>Final</option>
            </Select>
          </div>
          <span className="cell-sub">{rows.length} shown</span>
        </div>

        {exams.loading ? (
          <Spinner />
        ) : (
          <Table
            rows={rows}
            rowKey={(exam) => exam.id}
            empty="No exam matches this filter."
            columns={[
              {
                header: 'Exam',
                render: (exam) => (
                  <Link to={`/exams/${exam.id}`}>
                    <span className="cell-title">{exam.title}</span>
                    <span className="cell-sub">
                      {courses.data?.find((course) => course.id === exam.courseId)?.name ?? `Course #${exam.courseId}`}
                    </span>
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
                render: (exam) =>
                  isStaff ? (
                    <div className="row-actions">
                      <Button variant="ghost" size="sm" onClick={() => openEdit(exam)}>
                        Edit
                      </Button>
                      <Button variant="danger" size="sm" onClick={() => setRemoving(exam)}>
                        Delete
                      </Button>
                    </div>
                  ) : (
                    <div className="row-actions">
                      <Link to={`/exams/${exam.id}`}>Open</Link>
                    </div>
                  )
              }
            ]}
          />
        )}
      </Card>

      <Modal
        title={editing ? 'Edit exam' : 'New exam'}
        open={open}
        onClose={() => setOpen(false)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button onClick={save} disabled={busy}>
              {busy ? 'Saving…' : 'Save exam'}
            </Button>
          </>
        }
      >
        <Field label="Title">
          <Input value={form.title} onChange={(event) => setForm({ ...form, title: event.target.value })} />
        </Field>
        <Field label="Type">
          <Select value={form.type} onChange={(event) => setForm({ ...form, type: Number(event.target.value) })}>
            <option value={1}>Quiz</option>
            <option value={2}>Final</option>
          </Select>
        </Field>
        <Field label="Course">
          <Select
            value={form.courseId}
            onChange={(event) => setForm({ ...form, courseId: Number(event.target.value) })}
          >
            <option value={0}>Select a course</option>
            {(courses.data ?? []).map((course) => (
              <option key={course.id} value={course.id}>
                {course.name}
              </option>
            ))}
          </Select>
        </Field>
        <Field label="Number of questions" hint={editing ? 'Leave 0 to keep the current value.' : undefined}>
          <Input
            type="number"
            min={0}
            value={form.numberOfQuestions}
            onChange={(event) => setForm({ ...form, numberOfQuestions: Number(event.target.value) })}
          />
        </Field>
      </Modal>

      <Confirm
        open={removing !== null}
        title="Delete exam"
        message={`Delete "${removing?.title}"? Students lose access to it.`}
        onConfirm={remove}
        onCancel={() => setRemoving(null)}
      />
    </>
  );
}
