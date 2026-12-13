import { useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/services';
import {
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
import type { Student } from '../api/types';

export default function StudentsPage() {
  const toast = useToast();
  const students = useApi(() => api.students.list(), []);
  const [search, setSearch] = useState('');
  const [form, setForm] = useState({ name: '', email: '', username: '', passwordHash: '' });
  const [editing, setEditing] = useState<Student | null>(null);
  const [open, setOpen] = useState(false);
  const [removing, setRemoving] = useState<Student | null>(null);
  const [busy, setBusy] = useState(false);

  const openCreate = () => {
    setEditing(null);
    setForm({ name: '', email: '', username: '', passwordHash: '' });
    setOpen(true);
  };

  const openEdit = (student: Student) => {
    setEditing(student);
    setForm({ name: student.name, email: student.email, username: student.username, passwordHash: '' });
    setOpen(true);
  };

  const save = async () => {
    setBusy(true);
    try {
      if (editing) {
        await api.students.update(editing.id, {
          name: form.name,
          email: form.email,
          username: form.username,
          passwordHash: form.passwordHash || undefined
        });
        toast.push('Student updated.');
      } else {
        await api.students.create(form);
        toast.push('Student created.');
      }
      setOpen(false);
      students.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  const remove = async () => {
    if (!removing) return;
    try {
      await api.students.remove(removing.id);
      toast.push('Student deleted.');
      setRemoving(null);
      students.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const rows = (students.data ?? []).filter((student) =>
    `${student.name} ${student.email} ${student.username}`.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <>
      <PageHeader
        title="Students"
        subtitle="Accounts, enrollments and exam history."
        actions={<Button onClick={openCreate}>New student</Button>}
      />

      {students.error && <ErrorBanner message={students.error} onRetry={students.reload} />}

      <Card>
        <div className="card-header">
          <Input
            placeholder="Search students"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            style={{ maxWidth: 280 }}
          />
          <span className="cell-sub">{rows.length} shown</span>
        </div>

        {students.loading ? (
          <Spinner />
        ) : (
          <Table
            rows={rows}
            rowKey={(student) => student.id}
            empty="No student matches this search."
            columns={[
              {
                header: 'Student',
                render: (student) => (
                  <Link to={`/students/${student.id}`}>
                    <span className="cell-title">{student.name}</span>
                    <span className="cell-sub">{student.email}</span>
                  </Link>
                )
              },
              { header: 'Username', render: (student) => student.username },
              {
                header: '',
                render: (student) => (
                  <div className="row-actions">
                    <Button variant="ghost" size="sm" onClick={() => openEdit(student)}>
                      Edit
                    </Button>
                    <Button variant="danger" size="sm" onClick={() => setRemoving(student)}>
                      Delete
                    </Button>
                  </div>
                )
              }
            ]}
          />
        )}
      </Card>

      <Modal
        title={editing ? 'Edit student' : 'New student'}
        open={open}
        onClose={() => setOpen(false)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button onClick={save} disabled={busy}>
              {busy ? 'Saving…' : 'Save student'}
            </Button>
          </>
        }
      >
        <Field label="Full name">
          <Input value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} />
        </Field>
        <Field label="Username">
          <Input value={form.username} onChange={(event) => setForm({ ...form, username: event.target.value })} />
        </Field>
        <Field label="Email">
          <Input
            type="email"
            value={form.email}
            onChange={(event) => setForm({ ...form, email: event.target.value })}
          />
        </Field>
        <Field
          label="Password"
          hint={editing ? 'Leave empty to keep the current password.' : 'The student signs in with this password.'}
        >
          <Input
            type="text"
            value={form.passwordHash}
            onChange={(event) => setForm({ ...form, passwordHash: event.target.value })}
          />
        </Field>
      </Modal>

      <Confirm
        open={removing !== null}
        title="Delete student"
        message={`Delete ${removing?.name ?? 'this student'}? Their enrollments stop counting.`}
        onConfirm={remove}
        onCancel={() => setRemoving(null)}
      />
    </>
  );
}
