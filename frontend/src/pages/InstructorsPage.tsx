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
import type { Instructor } from '../api/types';

export default function InstructorsPage() {
  const toast = useToast();
  const instructors = useApi(() => api.instructors.list(), []);
  const [search, setSearch] = useState('');
  const [form, setForm] = useState({ name: '', email: '', username: '', passwordHash: '' });
  const [editing, setEditing] = useState<Instructor | null>(null);
  const [open, setOpen] = useState(false);
  const [removing, setRemoving] = useState<Instructor | null>(null);
  const [busy, setBusy] = useState(false);

  const openCreate = () => {
    setEditing(null);
    setForm({ name: '', email: '', username: '', passwordHash: '' });
    setOpen(true);
  };

  const openEdit = (instructor: Instructor) => {
    setEditing(instructor);
    setForm({ name: instructor.name, email: instructor.email, username: instructor.username, passwordHash: '' });
    setOpen(true);
  };

  const save = async () => {
    setBusy(true);
    try {
      if (editing) {
        await api.instructors.update(editing.id, {
          name: form.name,
          username: form.username,
          passwordHash: form.passwordHash || undefined
        });
        toast.push('Instructor updated.');
      } else {
        await api.instructors.create(form);
        toast.push('Instructor created.');
      }
      setOpen(false);
      instructors.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  const remove = async () => {
    if (!removing) return;
    try {
      await api.instructors.remove(removing.id);
      toast.push('Instructor deleted.');
      setRemoving(null);
      instructors.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const rows = (instructors.data ?? []).filter((instructor) =>
    `${instructor.name} ${instructor.email} ${instructor.username}`.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <>
      <PageHeader
        title="Instructors"
        subtitle="Teaching staff, their courses and their questions."
        actions={<Button onClick={openCreate}>New instructor</Button>}
      />

      {instructors.error && <ErrorBanner message={instructors.error} onRetry={instructors.reload} />}

      <Card>
        <div className="card-header">
          <Input
            placeholder="Search instructors"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            style={{ maxWidth: 280 }}
          />
          <span className="cell-sub">{rows.length} shown</span>
        </div>

        {instructors.loading ? (
          <Spinner />
        ) : (
          <Table
            rows={rows}
            rowKey={(instructor) => instructor.id}
            empty="No instructor matches this search."
            columns={[
              {
                header: 'Instructor',
                render: (instructor) => (
                  <Link to={`/instructors/${instructor.id}`}>
                    <span className="cell-title">{instructor.name}</span>
                    <span className="cell-sub">{instructor.email}</span>
                  </Link>
                )
              },
              { header: 'Username', render: (instructor) => instructor.username },
              {
                header: '',
                render: (instructor) => (
                  <div className="row-actions">
                    <Button variant="ghost" size="sm" onClick={() => openEdit(instructor)}>
                      Edit
                    </Button>
                    <Button variant="danger" size="sm" onClick={() => setRemoving(instructor)}>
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
        title={editing ? 'Edit instructor' : 'New instructor'}
        open={open}
        onClose={() => setOpen(false)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button onClick={save} disabled={busy}>
              {busy ? 'Saving…' : 'Save instructor'}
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
        {!editing && (
          <Field label="Email">
            <Input
              type="email"
              value={form.email}
              onChange={(event) => setForm({ ...form, email: event.target.value })}
            />
          </Field>
        )}
        <Field
          label="Password"
          hint={editing ? 'Leave empty to keep the current password.' : 'The instructor signs in with this password.'}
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
        title="Delete instructor"
        message={`Delete ${removing?.name ?? 'this instructor'}?`}
        onConfirm={remove}
        onCancel={() => setRemoving(null)}
      />
    </>
  );
}
