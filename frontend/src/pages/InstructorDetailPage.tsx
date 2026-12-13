import { Link, useParams } from 'react-router-dom';
import { api } from '../api/services';
import { Badge, Card, ErrorBanner, PageHeader, Spinner, Table, useApi } from '../components/ui';
import { levelLabel } from '../api/types';

export default function InstructorDetailPage() {
  const { id } = useParams();
  const instructorId = Number(id);

  const instructor = useApi(() => api.instructors.get(instructorId), [instructorId]);
  const courses = useApi(() => api.instructors.courses(instructorId), [instructorId]);
  const questions = useApi(() => api.instructors.questions(instructorId), [instructorId]);

  return (
    <>
      <PageHeader
        title={instructor.data?.name ?? 'Instructor'}
        subtitle={instructor.data ? `${instructor.data.email} · ${instructor.data.username}` : undefined}
        actions={<Link to="/instructors">Back to instructors</Link>}
      />

      {instructor.error && <ErrorBanner message={instructor.error} onRetry={instructor.reload} />}

      <div className="detail-grid">
        <div className="grid">
          <Card>
            <div className="card-header">
              <div>
                <h2>Courses taught</h2>
                <p>Courses assigned to this instructor.</p>
              </div>
            </div>

            {courses.loading ? (
              <Spinner />
            ) : (
              <Table
                rows={courses.data ?? []}
                rowKey={(course) => course.id}
                empty="No course is assigned to this instructor yet."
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
                  { header: 'Hours', render: (course) => course.hours }
                ]}
              />
            )}
          </Card>

          <Card>
            <div className="card-header">
              <div>
                <h2>Questions written</h2>
                <p>Questions this instructor owns.</p>
              </div>
            </div>

            {questions.loading ? (
              <Spinner />
            ) : (
              <Table
                rows={questions.data ?? []}
                rowKey={(question) => question.id}
                empty="This instructor has not written a question yet."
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
              <p>The stored instructor record.</p>
            </div>
          </div>

          <dl className="meta-list">
            <div>
              <dt>Instructor ID</dt>
              <dd>#{instructor.data?.id ?? '—'}</dd>
            </div>
            <div>
              <dt>Username</dt>
              <dd>{instructor.data?.username ?? '—'}</dd>
            </div>
            <div>
              <dt>Email</dt>
              <dd>{instructor.data?.email ?? '—'}</dd>
            </div>
            <div>
              <dt>Courses</dt>
              <dd>{courses.data?.length ?? 0}</dd>
            </div>
            <div>
              <dt>Questions</dt>
              <dd>{questions.data?.length ?? 0}</dd>
            </div>
          </dl>
        </Card>
      </div>
    </>
  );
}
