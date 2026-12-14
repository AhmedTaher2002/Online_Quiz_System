using ExaminationSystem.Application.Dtos.Other;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Infrastructure.Repositories;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Tests.Support;
using Xunit;

namespace ExaminationSystem.Tests.Services
{
    public class StudentServiceTests
    {
        private static StudentService CreateService(TestDatabase database)
        {
            return new StudentService(
                database.Mapper,
                new StudentRepository(database.Context),
                new StudentCourseRepository(database.Context),
                new StudentExamRepository(database.Context),
                new StudentAnswerRepository(database.Context),
                new ExamQuestionRepository(database.Context),
                new ChoiceRepository(database.Context),
                new CourseRepository(database.Context),
                database.PasswordService);
        }

        [Fact]
        public async Task Create_stores_a_hash_instead_of_the_password()
        {
            using var database = new TestDatabase();
            var service = CreateService(database);

            var result = await service.Create(new ExaminationSystem.Application.Dtos.Student.CreateStudentDTO
            {
                Name = "Nour Adel",
                Email = "nour@example.com",
                Username = "nour.adel",
                PasswordHash = "Secret123!"
            });

            Assert.True(result.IsSuccess);
            var stored = database.Context.Students.Single(student => student.Username == "nour.adel");
            Assert.NotEqual("Secret123!", stored.PasswordHash);
            Assert.True(database.PasswordService.Verify(stored.PasswordHash, "Secret123!"));
        }

        [Fact]
        public async Task EnrollInCourse_refuses_a_second_enrollment()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var student = database.AddStudent();
            database.Enroll(student.ID, course.ID);
            var service = CreateService(database);

            var result = await service.EnrollInCourse(new StudentCourseDTO { StudentId = student.ID, CourseId = course.ID });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.StudentAlreadyAssignedToCourse, result.IsError);
        }

        [Fact]
        public async Task EnrollInCourse_refuses_an_unknown_student()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var service = CreateService(database);

            var result = await service.EnrollInCourse(new StudentCourseDTO { StudentId = 404, CourseId = course.ID });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.InvalidStudentId, result.IsError);
        }

        [Fact]
        public async Task StartExam_refuses_a_student_who_is_not_assigned_to_the_exam()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var student = database.AddStudent();
            var service = CreateService(database);

            var result = await service.StartExam(new StudentExamDTO { StudentId = student.ID, ExamId = exam.ID });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.StudentNotAssignedToCourse, result.IsError);
        }

        [Fact]
        public async Task StartExam_stamps_the_start_time_once()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var student = database.AddStudent();
            database.AssignExamToStudent(student.ID, exam.ID);
            var service = CreateService(database);

            var first = await service.StartExam(new StudentExamDTO { StudentId = student.ID, ExamId = exam.ID });
            var second = await service.StartExam(new StudentExamDTO { StudentId = student.ID, ExamId = exam.ID });

            Assert.True(first.IsSuccess);
            Assert.False(second.IsSuccess);
            Assert.Equal(ErrorCode.StudentStartedExam, second.IsError);
            var stored = database.Context.StudentExam.Single(se => se.StudentId == student.ID && se.ExamId == exam.ID);
            Assert.NotEqual(default, stored.StartedTime);
        }

        [Fact]
        public async Task SubmitAnswers_refuses_an_exam_that_was_not_started()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var question = database.AddQuestion(instructor.ID);
            var choice = database.AddChoice(question.ID, true);
            var student = database.AddStudent();
            database.AssignExamToStudent(student.ID, exam.ID);
            database.AssignQuestionToExam(exam.ID, question.ID);
            var service = CreateService(database);

            var result = await service.SubmitAnswers(new List<StudentAnswerDTO>
            {
                new() { StudentId = student.ID, ExamId = exam.ID, QuestionId = question.ID, SelectedChoiceId = choice.ID }
            });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.ExamNotStarted, result.IsError);
        }

        [Fact]
        public async Task SubmitAnswers_refuses_a_choice_that_belongs_to_another_question()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var question = database.AddQuestion(instructor.ID);
            var otherQuestion = database.AddQuestion(instructor.ID, "Other");
            var foreignChoice = database.AddChoice(otherQuestion.ID, true);
            var student = database.AddStudent();
            database.AssignExamToStudent(student.ID, exam.ID);
            database.AssignQuestionToExam(exam.ID, question.ID);
            var service = CreateService(database);
            await service.StartExam(new StudentExamDTO { StudentId = student.ID, ExamId = exam.ID });

            var result = await service.SubmitAnswers(new List<StudentAnswerDTO>
            {
                new() { StudentId = student.ID, ExamId = exam.ID, QuestionId = question.ID, SelectedChoiceId = foreignChoice.ID }
            });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.InvalidChoice, result.IsError);
        }

        [Fact]
        public async Task SubmitAnswers_stores_the_answer_for_a_started_exam()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var question = database.AddQuestion(instructor.ID);
            var choice = database.AddChoice(question.ID, true);
            var student = database.AddStudent();
            database.AssignExamToStudent(student.ID, exam.ID);
            database.AssignQuestionToExam(exam.ID, question.ID);
            var service = CreateService(database);
            await service.StartExam(new StudentExamDTO { StudentId = student.ID, ExamId = exam.ID });

            var result = await service.SubmitAnswers(new List<StudentAnswerDTO>
            {
                new() { StudentId = student.ID, ExamId = exam.ID, QuestionId = question.ID, SelectedChoiceId = choice.ID }
            });

            Assert.True(result.IsSuccess);
            Assert.Single(database.Context.StudentAnswers.Where(answer => answer.StudentId == student.ID));
        }

        [Fact]
        public async Task GetExamsForStudent_returns_the_students_exams()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID, "Midterm");
            var student = database.AddStudent();
            database.AssignExamToStudent(student.ID, exam.ID);
            var service = CreateService(database);

            var result = await service.GetExamsForStudent(student.ID);

            Assert.True(result.IsSuccess);
            var entry = Assert.Single(result.Data!);
            Assert.Equal("Yara Hassan", entry.Name);
            Assert.Equal("Midterm", Assert.Single(entry.getAllExamsDTO).Title);
        }

        [Fact]
        public async Task GetExamsForStudent_reports_an_unknown_student()
        {
            using var database = new TestDatabase();
            var service = CreateService(database);

            var result = await service.GetExamsForStudent(404);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.InvalidStudentId, result.IsError);
        }

        [Fact]
        public async Task SoftDeleteStudentFromCourse_removes_the_enrollment()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var student = database.AddStudent();
            database.Enroll(student.ID, course.ID);
            var service = CreateService(database);

            var result = await service.SoftDeleteStudentFromCourse(new StudentCourseDTO { StudentId = student.ID, CourseId = course.ID });

            Assert.True(result.IsSuccess);
            var enrollment = database.Context.StudentCourses.Single(sc => sc.StudentId == student.ID && sc.CourseId == course.ID);
            Assert.True(enrollment.IsDeleted);
        }
    }
}
