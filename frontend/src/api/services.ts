import client, { unwrap, unwrapList } from './client';
import type {
  Choice,
  Course,
  Enrollment,
  Exam,
  Instructor,
  Question,
  Student,
  StudentAnswerRow,
  StudentExamSummary
} from './types';

const courses = {
  list: () => unwrapList<Course>(client.get('/Course/Courses')),
  get: (id: number) => unwrap<Course>(client.get(`/Course/GetByID/${id}`)),
  filter: (params: { id?: number; name?: string; hours?: number }) =>
    unwrapList<Course>(client.get('/Course/filter', { params })),
  create: (body: { name: string; description: string; hours: number; instructorID: number }) =>
    unwrap<boolean>(client.post('/Course', body)),
  update: (id: number, body: { name?: string; description?: string; hours?: number; instructorId?: number }) =>
    unwrap<boolean>(client.put(`/Course/Update${id}`, body)),
  remove: (id: number) => unwrap<boolean>(client.delete(`/Course/${id}`)),
  students: (courseId: number) => unwrapList<Enrollment>(client.get(`/Course/${courseId}/students`)),
  assignInstructor: (courseId: number, instructorId: number) =>
    unwrap<boolean>(client.post(`/Course/${courseId}/AssignInstructor/${instructorId}`)),
  assignExam: (courseId: number, examId: number) =>
    unwrap<boolean>(client.post(`/Course/${courseId}/AssignExam/${examId}`)),
  exams: (courseId: number) => unwrapList<Exam>(client.get(`/Course/${courseId}/exams`))
};

const exams = {
  list: () => unwrapList<Exam>(client.get('/Exam')),
  get: (id: number) => unwrap<Exam>(client.get(`/Exam/${id}`)),
  filter: (params: { id?: number; title?: string; type?: number }) =>
    unwrapList<Exam>(client.get('/Exam/filter', { params })),
  create: (body: { title: string; type: number; courseId: number; numberOfQuestions: number }) =>
    unwrap<boolean>(client.post('/Exam', body)),
  update: (id: number, body: { title?: string; type?: number; courseId?: number; numberOfQuestions?: number }) =>
    unwrap<boolean>(client.put(`/Exam/${id}`, body)),
  remove: (id: number) => unwrap<boolean>(client.delete(`/Exam/${id}`)),
  questions: (id: number) => unwrapList<Question>(client.get(`/Exam/${id}/questions`)),
  assignQuestion: (examId: number, questionId: number) =>
    unwrap<boolean>(client.post('/Exam/assign-question', { examId, questionId })),
  evaluate: (id: number) => unwrap<boolean>(client.post(`/Exam/${id}/evaluate`))
};

const questions = {
  list: () => unwrapList<Question>(client.get('/Question')),
  get: (id: number) => unwrap<Question>(client.get(`/Question/${id}`)),
  filter: (params: { id?: number; text?: string; level?: number }) =>
    unwrapList<Question>(client.get('/Question/filter', { params })),
  create: (body: { text: string; level: number; instructorId: number }) =>
    unwrap<boolean>(client.post('/Question', body)),
  update: (id: number, body: { text?: string; level?: number }) =>
    unwrap<boolean>(client.put(`/Question/${id}`, body)),
  remove: (id: number) => unwrap<boolean>(client.delete(`/Question/${id}`)),
  byInstructor: (instructorId: number) => unwrapList<Question>(client.get(`/Question/instructor/${instructorId}`)),
  byLevel: (level: number) => unwrapList<Question>(client.get(`/Question/level/${level}`))
};

const choices = {
  list: () => unwrapList<Choice>(client.get('/Choice')),
  get: (id: number) => unwrap<Choice>(client.get(`/Choice/${id}`)),
  byQuestion: (questionId: number) => unwrapList<Choice>(client.get(`/Choice/question/${questionId}`)),
  create: (body: { text: string; isCorrect: boolean; questionId: number }) =>
    unwrap<boolean>(client.post('/Choice', body)),
  update: (id: number, body: { text?: string; isCorrect?: boolean; questionId?: number }) =>
    unwrap<boolean>(client.put(`/Choice/${id}`, body)),
  remove: (id: number) => unwrap<boolean>(client.delete(`/Choice/${id}`))
};

const students = {
  list: () => unwrapList<Student>(client.get('/Student')),
  get: (id: number) => unwrap<Student>(client.get(`/Student/${id}`)),
  filter: (params: { id?: number; name?: string; email?: string }) =>
    unwrapList<Student>(client.get('/Student/filter', { params })),
  create: (body: { name: string; email: string; username: string; passwordHash: string }) =>
    unwrap<boolean>(client.post('/Student', body)),
  update: (id: number, body: { name?: string; username?: string; email?: string; passwordHash?: string }) =>
    unwrap<boolean>(client.put(`/Student/${id}`, body)),
  remove: (id: number) => unwrap<boolean>(client.delete(`/Student/${id}`)),
  enroll: (studentId: number, courseId: number) =>
    unwrap<boolean>(client.post('/Student/enroll', { studentId, courseId })),
  unenroll: (studentId: number, courseId: number) =>
    unwrap<boolean>(client.delete('/Student/course/remove', { data: { studentId, courseId } })),
  courses: (id: number) => unwrapList<Course>(client.get(`/Student/${id}/courses`)),
  exams: (id: number) => unwrapList<StudentExamSummary>(client.get(`/Student/${id}/exams`)),
  startExam: (studentId: number, examId: number) =>
    unwrap<boolean>(client.post('/Student/exam/start', { studentId, examId })),
  submitAnswers: (answers: { studentId: number; examId: number; questionId: number; selectedChoiceId: number }[]) =>
    unwrap<boolean>(client.post('/Student/exam/submit', answers))
};

const instructors = {
  list: () => unwrapList<Instructor>(client.get('/Instructor/Instructors')),
  get: (id: number) => unwrap<Instructor>(client.get(`/Instructor/${id}`)),
  filter: (params: { id?: number; name?: string; username?: string; email?: string }) =>
    unwrapList<Instructor>(client.get('/Instructor/filter', { params })),
  create: (body: { name: string; email: string; username: string; passwordHash: string }) =>
    unwrap<boolean>(client.post('/Instructor', body)),
  update: (id: number, body: { name?: string; username?: string; passwordHash?: string }) =>
    unwrap<boolean>(client.put(`/Instructor/${id}`, body)),
  remove: (id: number) => unwrap<boolean>(client.delete(`/Instructor/${id}`)),
  courses: (id: number) => unwrapList<Course>(client.get(`/Instructor/${id}/courses`)),
  courseStudents: (courseId: number) => unwrapList<Student>(client.get(`/Instructor/course/${courseId}/students`)),
  questions: (id: number) => unwrapList<Question>(client.get(`/Instructor/${id}/questions`)),
  examQuestions: (examId: number) => unwrapList<Question>(client.get(`/Instructor/exam/${examId}/questions`)),
  studentAnswers: (studentId: number, examId: number) =>
    unwrapList<StudentAnswerRow>(client.post('/Instructor/student/answers', { studentId, examId })),
  assignStudent: (studentId: number, courseId: number) =>
    unwrap<boolean>(client.post('/Instructor/assign/student', { studentId, courseId })),
  assignExamToCourse: (courseId: number, examId: number) =>
    unwrap<boolean>(client.post('/Instructor/assign/exam', { courseId, examId })),
  assignStudentToExam: (studentId: number, examId: number) =>
    unwrap<boolean>(client.post('/Instructor/assign/exam/student', { studentId, examId })),
  addQuestionToExam: (examId: number, questionId: number) =>
    unwrap<boolean>(client.post('/Instructor/assign/question', { examId, questionId })),
  removeQuestionFromExam: (examId: number, questionId: number) =>
    unwrap<boolean>(client.delete('/Instructor/remove/question', { data: { examId, questionId } }))
};

const auth = {
  login: (emailOrUsername: string, password: string) =>
    unwrap<string>(client.post('/auth/login', { emailOrUsername, password }))
};

export const api = { auth, courses, exams, questions, choices, students, instructors };
