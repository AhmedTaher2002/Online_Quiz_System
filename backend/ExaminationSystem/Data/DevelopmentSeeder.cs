using ExaminationSystem.Helper;
using ExaminationSystem.Models;
using ExaminationSystem.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Data
{
    /// <summary>
    /// Development-only demo data so the API and the frontend can be explored without a
    /// SQL Server instance. It never runs outside the Development environment.
    /// </summary>
    public static class DevelopmentSeeder
    {
        public const string DemoPassword = "Passw0rd!";

        public static async Task SeedAsync(Context context, IPasswordService passwordService)
        {
            if (await context.Courses.AnyAsync())
            {
                return;
            }

            var instructors = new[]
            {
                new Instructor { FullName = "Mona Adel", Username = "mona.adel", Email = "mona.adel@example.com", PasswordHash = passwordService.Hash(DemoPassword), Role = Role.Instructor },
                new Instructor { FullName = "Karim Fahmy", Username = "karim.fahmy", Email = "karim.fahmy@example.com", PasswordHash = passwordService.Hash(DemoPassword), Role = Role.Instructor }
            };
            context.Instructors.AddRange(instructors);

            var students = new[]
            {
                new Student { FullName = "Yara Hassan", Username = "yara.hassan", Email = "yara.hassan@example.com", PasswordHash = passwordService.Hash(DemoPassword), Role = Role.Student },
                new Student { FullName = "Omar Nabil", Username = "omar.nabil", Email = "omar.nabil@example.com", PasswordHash = passwordService.Hash(DemoPassword), Role = Role.Student },
                new Student { FullName = "Salma Fouad", Username = "salma.fouad", Email = "salma.fouad@example.com", PasswordHash = passwordService.Hash(DemoPassword), Role = Role.Student }
            };
            context.Students.AddRange(students);
            await context.SaveChangesAsync();

            var courses = new[]
            {
                new Course { Name = "C# Fundamentals", Description = "Types, collections, LINQ and the base class library.", Hours = 40, InstructorId = instructors[0].ID },
                new Course { Name = "ASP.NET Core Web API", Description = "REST design, EF Core, authentication and testing.", Hours = 60, InstructorId = instructors[0].ID },
                new Course { Name = "Database Design", Description = "Normalisation, indexing and query tuning on SQL Server.", Hours = 30, InstructorId = instructors[1].ID }
            };
            context.Courses.AddRange(courses);
            await context.SaveChangesAsync();

            var questions = new List<Question>();
            var questionTexts = new (string Text, QuestionLevel Level, int Instructor)[]
            {
                ("What does the var keyword do in C#?", QuestionLevel.Simple, 0),
                ("Which collection keeps unique items?", QuestionLevel.Simple, 0),
                ("What is the difference between an interface and an abstract class?", QuestionLevel.Medium, 0),
                ("When does a using statement dispose a resource?", QuestionLevel.Medium, 0),
                ("How does async/await avoid blocking a thread?", QuestionLevel.Hard, 0),
                ("What is the purpose of the DbContext in EF Core?", QuestionLevel.Simple, 1),
                ("Which HTTP verb should update a resource idempotently?", QuestionLevel.Simple, 1),
                ("Why is dependency injection useful for testing?", QuestionLevel.Medium, 1),
                ("What does a 401 response mean, and when is 403 correct?", QuestionLevel.Medium, 1),
                ("How do you prevent an N+1 query in EF Core?", QuestionLevel.Hard, 1),
                ("What is the third normal form?", QuestionLevel.Medium, 1),
                ("Why is an index on a foreign key usually worth adding?", QuestionLevel.Hard, 1)
            };

            foreach (var (text, level, instructorIndex) in questionTexts)
            {
                var question = new Question
                {
                    Text = text,
                    Level = level,
                    InstructorId = instructors[instructorIndex].ID
                };
                questions.Add(question);
                context.Questions.Add(question);
            }

            await context.SaveChangesAsync();

            var choices = new List<Choice>();
            foreach (var question in questions)
            {
                var correctIndex = question.ID % 4;
                for (var i = 0; i < 4; i++)
                {
                    var choice = new Choice
                    {
                        QuestionId = question.ID,
                        Text = i == correctIndex ? "This is the correct answer" : $"Distractor {i + 1}",
                        IsCorrect = i == correctIndex
                    };
                    choices.Add(choice);
                    context.Choices.Add(choice);
                }
            }

            await context.SaveChangesAsync();

            var exams = new[]
            {
                new Exam { Title = "C# Fundamentals Quiz 1", Type = ExamType.Quiz, CourseId = courses[0].ID, NumberOfQuestions = 3, DurationMinutes = 20 },
                new Exam { Title = "C# Fundamentals Final", Type = ExamType.Final, CourseId = courses[0].ID, NumberOfQuestions = 5, DurationMinutes = 60 },
                new Exam { Title = "Web API Quiz", Type = ExamType.Quiz, CourseId = courses[1].ID, NumberOfQuestions = 3, DurationMinutes = 25 },
                new Exam { Title = "Database Design Final", Type = ExamType.Final, CourseId = courses[2].ID, NumberOfQuestions = 4, DurationMinutes = 60 }
            };
            context.Exams.AddRange(exams);
            await context.SaveChangesAsync();

            var examQuestionIndexes = new Dictionary<int, int[]>
            {
                [0] = new[] { 0, 1, 2 },
                [1] = new[] { 0, 1, 2, 3, 4 },
                [2] = new[] { 5, 6, 7 },
                [3] = new[] { 5, 6, 10, 11 }
            };

            var examQuestions = new List<ExamQuestion>();
            for (var examIndex = 0; examIndex < exams.Length; examIndex++)
            {
                var indexes = examQuestionIndexes[examIndex];
                exams[examIndex].NumberOfQuestions = indexes.Length;
                foreach (var questionIndex in indexes)
                {
                    examQuestions.Add(new ExamQuestion { ExamId = exams[examIndex].ID, QuestionId = questions[questionIndex].ID });
                }
            }

            context.ExamQuestions.AddRange(examQuestions);

            var enrollments = new List<StudentCourse>();
            foreach (var student in students)
            {
                foreach (var course in courses)
                {
                    enrollments.Add(new StudentCourse { StudentId = student.ID, CourseId = course.ID });
                }
            }

            context.StudentCourses.AddRange(enrollments);
            await context.SaveChangesAsync();

            // A second student has two exams waiting, so the take-an-exam flow can be tried immediately.
            context.StudentExam.AddRange(
                new StudentExam { StudentId = students[1].ID, ExamId = exams[1].ID },
                new StudentExam { StudentId = students[1].ID, ExamId = exams[2].ID });
            await context.SaveChangesAsync();

            // One student already took the first quiz, so the results screens have something to show.
            var firstExam = exams[0];
            var submitted = new StudentExam
            {
                StudentId = students[0].ID,
                ExamId = firstExam.ID,
                StartedTime = DateTime.UtcNow.AddMinutes(-15),
                SubmissionTime = DateTime.UtcNow.AddMinutes(-5),
                IsSubmitted = true
            };
            context.StudentExam.Add(submitted);

            var examChoices = context.ExamQuestions
                .Where(eq => eq.ExamId == firstExam.ID)
                .Select(eq => eq.QuestionId)
                .ToList();

            var answers = new List<StudentAnswer>();
            foreach (var questionId in examChoices)
            {
                var correctChoice = choices.First(c => c.QuestionId == questionId && c.IsCorrect);
                answers.Add(new StudentAnswer
                {
                    StudentId = students[0].ID,
                    ExamId = firstExam.ID,
                    QuestionId = questionId,
                    SelectedChoiceId = correctChoice.ID
                });
            }

            context.StudentAnswers.AddRange(answers);
            submitted.Score = answers.Count == 0 ? 0 : 100m * answers.Count / examChoices.Count;

            await context.SaveChangesAsync();
        }
    }
}
