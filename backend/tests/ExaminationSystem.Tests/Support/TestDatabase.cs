using AutoMapper;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Options;
using ExaminationSystem.Api.Mapping;
using ExaminationSystem.Infrastructure.Security;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Tests.Support
{
    /// <summary>
    /// A real relational database (SQLite, in memory) shared by the repositories and the
    /// services under test, so the tests exercise the same EF Core queries the API runs.
    /// </summary>
    public sealed class TestDatabase : IDisposable
    {
        private readonly SqliteConnection _connection;

        public Context Context { get; }

        public IMapper Mapper { get; }

        public IPasswordService PasswordService { get; } = new PasswordService();

        public TestDatabase()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<Context>()
                .UseSqlite(_connection)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .Options;

            Context = new Context(options);
            Context.Database.EnsureCreated();

            Mapper = new MapperConfiguration(configuration => configuration.AddProfile<MappingHelper>()).CreateMapper();
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }

        public Instructor AddInstructor(string name = "Mona Adel", string username = "mona.adel")
        {
            var instructor = new Instructor
            {
                FullName = name,
                Username = username,
                Email = $"{username}@example.com",
                PasswordHash = PasswordService.Hash("Passw0rd!"),
                Role = Role.Instructor
            };

            Context.Instructors.Add(instructor);
            Context.SaveChanges();
            return instructor;
        }

        public Student AddStudent(string name = "Yara Hassan", string username = "yara.hassan")
        {
            var student = new Student
            {
                FullName = name,
                Username = username,
                Email = $"{username}@example.com",
                PasswordHash = PasswordService.Hash("Passw0rd!"),
                Role = Role.Student
            };

            Context.Students.Add(student);
            Context.SaveChanges();
            return student;
        }

        /// <summary>Stores a password as-is, the way accounts created before hashing look.</summary>
        public void SetStudentPasswordPlainText(int studentId, string password)
        {
            var student = Context.Students.AsTracking().Single(candidate => candidate.ID == studentId);
            student.PasswordHash = password;
            Context.SaveChanges();
            Context.ChangeTracker.Clear();
        }

        public Course AddCourse(int instructorId, string name = "C# Fundamentals", int hours = 40)
        {
            var course = new Course
            {
                Name = name,
                Description = $"{name} description",
                Hours = hours,
                InstructorId = instructorId
            };

            Context.Courses.Add(course);
            Context.SaveChanges();
            return course;
        }

        public Question AddQuestion(int instructorId, string text = "What does var do?", QuestionLevel level = QuestionLevel.Simple)
        {
            var question = new Question
            {
                Text = text,
                Level = level,
                InstructorId = instructorId
            };

            Context.Questions.Add(question);
            Context.SaveChanges();
            return question;
        }

        public Choice AddChoice(int questionId, bool isCorrect, string text = "Choice")
        {
            var choice = new Choice
            {
                Text = text,
                IsCorrect = isCorrect,
                QuestionId = questionId
            };

            Context.Choices.Add(choice);
            Context.SaveChanges();
            return choice;
        }

        public Exam AddExam(int courseId, string title = "Quiz 1", ExamType type = ExamType.Quiz, int durationMinutes = 30)
        {
            var exam = new Exam
            {
                Title = title,
                Type = type,
                CourseId = courseId,
                NumberOfQuestions = 1,
                DurationMinutes = durationMinutes
            };

            Context.Exams.Add(exam);
            Context.SaveChanges();
            return exam;
        }

        public void AssignQuestionToExam(int examId, int questionId)
        {
            Context.ExamQuestions.Add(new ExamQuestion { ExamId = examId, QuestionId = questionId });
            Context.SaveChanges();
        }

        public void Enroll(int studentId, int courseId)
        {
            Context.StudentCourses.Add(new StudentCourse { StudentId = studentId, CourseId = courseId });
            Context.SaveChanges();
        }

        public void AssignExamToStudent(int studentId, int examId)
        {
            Context.StudentExam.Add(new StudentExam { StudentId = studentId, ExamId = examId });
            Context.SaveChanges();
        }

        public void MarkExamSubmitted(int studentId, int examId)
        {
            var studentExam = Context.StudentExam.AsTracking().Single(se => se.StudentId == studentId && se.ExamId == examId);
            studentExam.StartedTime = DateTime.UtcNow.AddMinutes(-10);
            studentExam.IsSubmitted = true;
            Context.SaveChanges();
        }

        public void AddAnswer(int studentId, int examId, int questionId, int choiceId)
        {
            Context.StudentAnswers.Add(new StudentAnswer
            {
                StudentId = studentId,
                ExamId = examId,
                QuestionId = questionId,
                SelectedChoiceId = choiceId
            });
            Context.SaveChanges();
        }
    }
}
