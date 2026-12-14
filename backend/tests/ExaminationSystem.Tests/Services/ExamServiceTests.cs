using ExaminationSystem.Application.Dtos.Exam;
using ExaminationSystem.Application.Dtos.Other;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Infrastructure.Repositories;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Tests.Support;
using Xunit;

namespace ExaminationSystem.Tests.Services
{
    public class ExamServiceTests
    {
        private static ExamService CreateService(TestDatabase database)
        {
            return new ExamService(
                database.Mapper,
                new ExamRepository(database.Context),
                new CourseRepository(database.Context),
                new StudentRepository(database.Context),
                new StudentExamRepository(database.Context),
                new StudentAnswerRepository(database.Context),
                new ExamQuestionRepository(database.Context),
                new QuestionRepository(database.Context));
        }

        [Fact]
        public async Task Create_refuses_an_unknown_course()
        {
            using var database = new TestDatabase();
            var service = CreateService(database);

            var result = await service.Create(new CreateExamDTO { Title = "Quiz", CourseId = 404, NumberOfQuestions = 1 });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.InvalidCourseId, result.IsError);
        }

        [Fact]
        public async Task Create_stores_the_exam()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var service = CreateService(database);

            var result = await service.Create(new CreateExamDTO { Title = "Midterm", CourseId = course.ID, NumberOfQuestions = 5 });

            Assert.True(result.IsSuccess);
            Assert.Single(database.Context.Exams.Where(exam => exam.CourseId == course.ID));
        }

        [Fact]
        public async Task AssignQuestion_refuses_the_same_question_twice()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var question = database.AddQuestion(instructor.ID);
            database.AssignQuestionToExam(exam.ID, question.ID);
            var service = CreateService(database);

            var result = await service.AssignQuestion(new ExamQuestionDTO { ExamId = exam.ID, QuestionId = question.ID });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.QuestionAlreadyAssigned, result.IsError);
        }

        [Fact]
        public async Task AssignQuestion_refuses_an_unknown_question()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var service = CreateService(database);

            var result = await service.AssignQuestion(new ExamQuestionDTO { ExamId = exam.ID, QuestionId = 404 });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.InvalidQuestionId, result.IsError);
        }

        [Fact]
        public async Task GetExamQuestions_returns_the_assigned_questions()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var question = database.AddQuestion(instructor.ID, "What is a record?");
            database.AssignQuestionToExam(exam.ID, question.ID);
            var service = CreateService(database);

            var result = service.GetExamQuestions(exam.ID);

            Assert.True(result.IsSuccess);
            var returned = Assert.Single(result.Data!);
            Assert.Equal("What is a record?", returned.Text);
        }

        [Fact]
        public async Task EvaluateAllExams_reports_when_no_student_took_the_exam()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var service = CreateService(database);

            var result = await service.EvaluateAllExams(exam.ID);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.StudentNotAssignedToExam, result.IsError);
        }

        [Fact]
        public async Task EvaluateAllExams_scores_half_correct_answers_at_fifty()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var student = database.AddStudent();
            var exam = database.AddExam(course.ID);
            var first = database.AddQuestion(instructor.ID, "First");
            var second = database.AddQuestion(instructor.ID, "Second");
            var firstCorrect = database.AddChoice(first.ID, true, "right");
            var firstWrong = database.AddChoice(first.ID, false, "wrong");
            var secondWrong = database.AddChoice(second.ID, false, "wrong");
            database.AddChoice(second.ID, true, "right");
            database.AssignQuestionToExam(exam.ID, first.ID);
            database.AssignQuestionToExam(exam.ID, second.ID);
            database.AssignExamToStudent(student.ID, exam.ID);

            database.MarkExamSubmitted(student.ID, exam.ID);
            database.AddAnswer(student.ID, exam.ID, first.ID, firstCorrect.ID);
            database.AddAnswer(student.ID, exam.ID, second.ID, secondWrong.ID);

            var service = CreateService(database);
            var result = await service.EvaluateAllExams(exam.ID);

            Assert.True(result.IsSuccess);
            var stored = database.Context.StudentExam.Single(se => se.StudentId == student.ID && se.ExamId == exam.ID);
            Assert.Equal(50m, stored.Score);
        }

        [Fact]
        public async Task EvaluateAllExams_does_not_divide_by_zero_when_nothing_was_answered()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var student = database.AddStudent();
            var exam = database.AddExam(course.ID);
            database.AssignExamToStudent(student.ID, exam.ID);
            database.MarkExamSubmitted(student.ID, exam.ID);
            var service = CreateService(database);

            var result = await service.EvaluateAllExams(exam.ID);

            Assert.True(result.IsSuccess);
            var stored = database.Context.StudentExam.Single(se => se.StudentId == student.ID && se.ExamId == exam.ID);
            Assert.Equal(0m, stored.Score);
        }

        [Fact]
        public async Task Update_applies_only_the_supplied_fields()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID, "Quiz 1");
            var service = CreateService(database);

            var result = await service.Update(exam.ID, new UpdateExamDTO
            {
                Title = "Quiz 1 retake",
                CourseId = course.ID,
                NumberOfQuestions = 0
            });

            Assert.True(result.IsSuccess);
            var stored = database.Context.Exams.Single(e => e.ID == exam.ID);
            Assert.Equal("Quiz 1 retake", stored.Title);
            Assert.Equal(1, stored.NumberOfQuestions);
        }
    }
}
