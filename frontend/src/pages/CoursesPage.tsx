import { useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/services';
import { useAuth } from '../auth/AuthContext';
import {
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
import type { Course } from '../api/types';

const emptyForm = { name: '', description: '', hours: 20, instructorID: 0 };

export default function CoursesPage() {
  const { user } = useAuth();
  const isStaff = user?.role === 'Instructor' || user?.role === 'Admin';
  const toast = useToast();

  const courses = useApi(() => api.courses.list(), []);
  const instructors = useApi(() => api.instructors.list(), []);
  const [search, setSearch] = useState('');
  const [form, setForm] = useState(emptyForm);
  const [editing, setEditing] = useState<Course | null>(null);
  const [open, setOpen] = useState(false);
  const [removing, setRemoving] = useState<Course | null>(null);
  const [busy, setBusy] = useState(false);

  const openCreate = () => {
    setEditing(null);
    setForm({ ...emptyForm, instructorID: instructors.data?.[0]?.id ?? 0 });
    setOpen(true);
  };

  const openEdit = (course: Course) => {
    setEditing(course);
    setForm({
      name: course.name,
      description: course.description,
      hours: course.hours,
      instructorID: course.instructor?.id ?? 0
    });
    setOpen(true);
  };

  const save = async () => {
    setBusy(true);
    try {
      if (editing) {
        await api.courses.update(editing.id, {
          name: form.name,
          description: form.description,
          hours: form.hours,
          instructorId: form.instructorID
        });
        toast.push('Course updated.');
      } else {
        await api.courses.create({
          name: form.name,
          description: form.description,
          hours: form.hours,
          instructorID: form.instructorID
        });
        toast.push('Course created.');
      }
      setOpen(false);
      courses.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setBusy(false);
    }
  };

  const remove = async () => {
    if (!removing) return;
    try {
      await api.courses.remove(removing.id);
      toast.push('Course deleted.');
      setRemoving(null);
      courses.reload();
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    }
  };

  const rows = (courses.data ?? []).filter((course) =>
    `${course.name} ${course.instructor?.name ?? ''}`.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <>
      <PageHeader
        title="Courses"
        subtitle="Every course in the catalogue, with its instructor and length."
        actions={isStaff ? <Button onClick={openCreate}>New course</Button> : undefined}
      />

      {courses.error && <ErrorBanner message={courses.error} onRetry={courses.reload} />}

      <Card>
        <div className="card-header">
          <div className="toolbar">
            <Input
              placeholder="Search by course or instructor"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />
          </div>
          <span className="cell-sub">{rows.length} shown</span>
        </div>

        {courses.loading ? (
          <Spinner />
        ) : (
          <Table
            rows={rows}
            rowKey={(course) => course.id}
            empty="No course matches this search."
            columns={[
              {
                header: 'Course',
                render: (course) => (
                  <Link to={`/courses/${course.id}`}>
                    <span className="cell-title">{course.name}</span>
                    <span className="cell-sub">{course.description}</span>
                  </Link>
                )
              },
              { header: 'Instructor', render: (course) => course.instructor?.name ?? '—' },
              { header: 'Hours', render: (course) => course.hours },
              {
                header: '',
                render: (course) =>
                  isStaff ? (
                    <div className="row-actions">
                      <Button variant="ghost" size="sm" onClick={() => openEdit(course)}>
                        Edit
                      </Button>
                      <Button variant="danger" size="sm" onClick={() => setRemoving(course)}>
                        Delete
                      </Button>
                    </div>
                  ) : (
                    <div className="row-actions">
                      <Link to={`/courses/${course.id}`}>Open</Link>
                    </div>
                  )
              }
            ]}
          />
        )}
      </Card>

      <Modal
        title={editing ? 'Edit course' : 'New course'}
        open={open}
        onClose={() => setOpen(false)}
        footer={
          <>
            <Button variant="subtle" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button onClick={save} disabled={busy}>
              {busy ? 'Saving…' : 'Save course'}
            </Button>
          </>
        }
      >
        <Field label="Name">
          <Input value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} />
        </Field>
        <Field label="Description">
          <TextArea
            value={form.description}
            onChange={(event) => setForm({ ...form, description: event.target.value })}
          />
        </Field>
        <Field label="Hours">
          <Input
            type="number"
            min={1}
            value={form.hours}
            onChange={(event) => setForm({ ...form, hours: Number(event.target.value) })}
          />
        </Field>
        <Field label="Instructor">
          <Select
            value={form.instructorID}
            onChange={(event) => setForm({ ...form, instructorID: Number(event.target.value) })}
          >
            <option value={0}>Select an instructor</option>
            {(instructors.data ?? []).map((instructor) => (
              <option key={instructor.id} value={instructor.id}>
                {instructor.name}
              </option>
            ))}
          </Select>
        </Field>
      </Modal>

      <Confirm
        open={removing !== null}
        title="Delete course"
        message={`Delete "${removing?.name}"? Its exams are deleted with it.`}
        onConfirm={remove}
        onCancel={() => setRemoving(null)}
      />
    </>
  );
}
