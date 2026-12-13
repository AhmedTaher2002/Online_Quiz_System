import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/services';
import { useAuth } from '../auth/AuthContext';
import { Badge, Button, Card, ErrorBanner, PageHeader, Spinner, useApi, useToast } from '../components/ui';
import { levelLabel } from '../api/types';

export default function TakeExamPage() {
  const { examId } = useParams();
  const id = Number(examId);
  const { user } = useAuth();
  const navigate = useNavigate();
  const toast = useToast();

  const exam = useApi(() => api.exams.get(id), [id]);
  const questions = useApi(() => api.exams.questions(id), [id]);
  const [answers, setAnswers] = useState<Record<number, { choiceId: number; choices: { id: number; text: string }[] }>>({});
  const [loadingChoices, setLoadingChoices] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    const loaded = questions.data;
    if (!loaded || loaded.length === 0) {
      return;
    }

    let active = true;
    setLoadingChoices(true);

    Promise.all(
      loaded.map(async (question) => {
        const choices = await api.choices.byQuestion(question.id);
        return [question.id, choices.map((choice) => ({ id: choice.id, text: choice.text }))] as const;
      })
    )
      .then((entries) => {
        if (!active) return;
        const next: typeof answers = {};
        for (const [questionId, choices] of entries) {
          next[questionId] = { choiceId: 0, choices };
        }
        setAnswers(next);
      })
      .catch((failure: Error) => {
        if (active) toast.push(failure.message, 'error');
      })
      .finally(() => {
        if (active) setLoadingChoices(false);
      });

    return () => {
      active = false;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [questions.data]);

  const submit = async () => {
    const payload = Object.entries(answers)
      .filter(([, answer]) => answer.choiceId > 0)
      .map(([questionId, answer]) => ({
        studentId: user?.id ?? 0,
        examId: id,
        questionId: Number(questionId),
        selectedChoiceId: answer.choiceId
      }));

    if (payload.length === 0) {
      toast.push('Choose an answer before submitting.', 'error');
      return;
    }

    setSubmitting(true);
    try {
      await api.students.submitAnswers(payload);
      toast.push('Answers submitted.');
      navigate('/my-exams');
    } catch (failure) {
      toast.push((failure as Error).message, 'error');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <>
      <PageHeader
        title={exam.data?.title ?? 'Exam'}
        subtitle="Pick one choice per question, then submit the whole set."
        actions={<Button variant="subtle" onClick={() => navigate('/my-exams')}>Leave</Button>}
      />

      {questions.error && <ErrorBanner message={questions.error} onRetry={questions.reload} />}

      <Card>
        <div className="card-header">
          <div>
            <h2>Questions</h2>
            <p>{questions.data?.length ?? 0} question(s) in this exam.</p>
          </div>
          {loadingChoices && <Spinner label="Loading choices" />}
        </div>

        {questions.loading ? (
          <Spinner />
        ) : (
          (questions.data ?? []).map((question, index) => (
            <div className="exam-question" key={question.id}>
              <h3>
                {index + 1}. {question.text} <Badge tone="neutral">{levelLabel(question.level)}</Badge>
              </h3>

              {(answers[question.id]?.choices ?? []).length > 0 ? (
                answers[question.id].choices.map((choice) => (
                  <label
                    key={choice.id}
                    className={`choice-row${answers[question.id].choiceId === choice.id ? ' selected' : ''}`}
                  >
                    <input
                      type="radio"
                      name={`question-${question.id}`}
                      checked={answers[question.id].choiceId === choice.id}
                      onChange={() =>
                        setAnswers((current) => ({
                          ...current,
                          [question.id]: { ...current[question.id], choiceId: choice.id }
                        }))
                      }
                    />
                    {choice.text}
                  </label>
                ))
              ) : (
                <span className="cell-sub">No choices recorded for this question yet.</span>
              )}
            </div>
          ))
        )}

        <div style={{ marginTop: 18 }}>
          <Button onClick={submit} disabled={submitting}>
            {submitting ? 'Submitting…' : 'Submit answers'}
          </Button>
        </div>
      </Card>
    </>
  );
}
