export type Role = 'Admin' | 'Instructor' | 'Student';

export interface SessionUser {
  id: number;
  name: string;
  role: Role;
}

export interface Course {
  id: number;
  name: string;
  description: string;
  hours: number;
  instructor: { id: number; name: string };
}

export interface Exam {
  id: number;
  title: string;
  type: number;
  courseId: number;
}

export interface Question {
  id: number;
  text: string;
  level: number;
}

export interface Choice {
  id: number;
  text: string;
  isCorrect: boolean;
  questionId: number;
}

export interface Student {
  id: number;
  name: string;
  username: string;
  email: string;
}

export interface Instructor {
  id: number;
  name: string;
  username: string;
  email: string;
}

export interface Enrollment {
  studentId: number;
  courseId: number;
}

export interface StudentExamSummary {
  name: string;
  studentId: string;
  getAllExamsDTO: Exam[];
}

export interface StudentAnswerRow {
  text: string;
  level: number;
  selectedChoiceId: number;
  getChoiceByIdDTO: Choice[];
}

export const examTypeLabel = (type: number) => (type === 2 ? 'Final' : 'Quiz');

export const levelLabel = (level: number) =>
  level === 3 ? 'Hard' : level === 2 ? 'Medium' : 'Simple';
