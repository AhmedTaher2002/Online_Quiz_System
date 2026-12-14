using ExaminationSystem.Application.Dtos.Course;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Options;
using ExaminationSystem.Api.Mapping;
using ExaminationSystem.Infrastructure.Security;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Infrastructure.Repositories;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Tests.Support;
using Xunit;

namespace ExaminationSystem.Tests.Services
{
    public class CourseServiceTests
    {
        private static CourseService CreateService(TestDatabase database)
        {
            return new CourseService(
                database.Mapper,
                new CourseRepository(database.Context),
                new ExamRepository(database.Context),
                new InstructorRepository(database.Context),
                new StudentCourseRepository(database.Context));
        }

        [Fact]
        public async Task Create_refuses_a_duplicate_course_name()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            database.AddCourse(instructor.ID, "C# Fundamentals");
            var service = CreateService(database);

            var result = await service.Create(new CreateCourseDTO
            {
                Name = "C# Fundamentals",
                Description = "Again",
                Hours = 10,
                InstructorID = instructor.ID
            });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.CourseAlreadyExists, result.IsError);
        }

        [Fact]
        public async Task Create_refuses_an_unknown_instructor()
        {
            using var database = new TestDatabase();
            var service = CreateService(database);

            var result = await service.Create(new CreateCourseDTO
            {
                Name = "New course",
                Description = "Description",
                Hours = 10,
                InstructorID = 404
            });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.InvalidInstructorId, result.IsError);
        }

        [Fact]
        public async Task Create_stores_the_course()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var service = CreateService(database);

            var result = await service.Create(new CreateCourseDTO
            {
                Name = "Clean Architecture",
                Description = "Layers and boundaries",
                Hours = 24,
                InstructorID = instructor.ID
            });

            Assert.True(result.IsSuccess);
            var stored = database.Context.Courses.Single(course => course.Name == "Clean Architecture");
            Assert.Equal(24, stored.Hours);
        }

        [Fact]
        public async Task Update_applies_only_the_supplied_fields()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID, "Database Design", 30);
            var service = CreateService(database);

            var result = await service.Update(course.ID, new UpdateCourseDTO
            {
                Name = null,
                Description = null,
                Hours = 45,
                InstructorId = instructor.ID
            });

            Assert.True(result.IsSuccess);
            var stored = database.Context.Courses.Single(c => c.ID == course.ID);
            Assert.Equal(45, stored.Hours);
            Assert.Equal("Database Design", stored.Name);
            Assert.Equal(instructor.ID, stored.InstructorId);
        }

        [Fact]
        public async Task Update_reports_a_missing_course()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var service = CreateService(database);

            var result = await service.Update(404, new UpdateCourseDTO { Hours = 5, InstructorId = instructor.ID });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.InvalidCourseId, result.IsError);
        }

        [Fact]
        public async Task SoftDelete_also_soft_deletes_the_course_exams()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            var exam = database.AddExam(course.ID);
            var service = CreateService(database);

            var result = await service.SoftDelete(course.ID);

            Assert.True(result.IsSuccess);
            var storedExam = database.Context.Exams.Single(e => e.ID == exam.ID);
            Assert.True(storedExam.IsDeleted);
        }

        [Fact]
        public async Task GetAll_returns_the_courses_with_their_instructor()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            database.AddCourse(instructor.ID);
            var service = CreateService(database);

            var result = await service.GetAll();

            Assert.True(result.IsSuccess);
            var course = Assert.Single(result.Data!);
            Assert.Equal("Mona Adel", course.Instructor.Name);
        }
    }
}
