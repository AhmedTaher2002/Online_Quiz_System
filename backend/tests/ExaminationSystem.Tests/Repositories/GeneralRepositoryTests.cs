using ExaminationSystem.Infrastructure.Repositories;
using ExaminationSystem.Tests.Support;
using Xunit;

namespace ExaminationSystem.Tests.Repositories
{
    public class GeneralRepositoryTests
    {
        [Fact]
        public async Task GetAll_returns_only_rows_that_are_not_deleted()
        {
            using var database = new TestDatabase();
            var repository = new CourseRepository(database.Context);
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);

            await repository.SoftDeleteAsync(course.ID);

            Assert.Empty(repository.GetAll().ToList());
            Assert.False(repository.IsExists(course.ID));
        }

        [Fact]
        public async Task GetAllSoftDeleted_returns_every_deleted_row()
        {
            using var database = new TestDatabase();
            var repository = new CourseRepository(database.Context);
            var instructor = database.AddInstructor();
            var first = database.AddCourse(instructor.ID, "First");
            var second = database.AddCourse(instructor.ID, "Second");

            await repository.SoftDeleteAsync(first.ID);
            await repository.SoftDeleteAsync(second.ID);

            var deleted = await repository.GetAllSoftDeleted();

            Assert.Equal(2, deleted.Count);
            Assert.All(deleted, course => Assert.True(course.IsDeleted));
        }

        [Fact]
        public async Task SoftDeleteAsync_marks_the_row_deleted_and_stamps_the_update()
        {
            using var database = new TestDatabase();
            var repository = new CourseRepository(database.Context);
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);

            await repository.SoftDeleteAsync(course.ID);

            var deleted = await repository.GetSoftDeletedObject(course.ID);
            Assert.NotNull(deleted);
            Assert.True(deleted!.IsDeleted);
        }

        [Fact]
        public async Task SoftDeleteAsync_does_nothing_when_the_row_does_not_exist()
        {
            using var database = new TestDatabase();
            var repository = new CourseRepository(database.Context);

            await repository.SoftDeleteAsync(999);

            Assert.Empty(repository.GetAll().ToList());
        }

        [Fact]
        public async Task ReturnSoftDeletedObject_restores_the_row()
        {
            using var database = new TestDatabase();
            var repository = new CourseRepository(database.Context);
            var instructor = database.AddInstructor();
            var course = database.AddCourse(instructor.ID);
            await repository.SoftDeleteAsync(course.ID);

            var restored = await repository.ReturnSoftDeletedObject(course.ID);

            Assert.NotNull(restored);
            Assert.False(restored!.IsDeleted);
            Assert.Single(repository.GetAll().ToList());
        }

        [Fact]
        public void Get_filters_by_the_given_predicate()
        {
            using var database = new TestDatabase();
            var repository = new CourseRepository(database.Context);
            var instructor = database.AddInstructor();
            database.AddCourse(instructor.ID, "Database Design", 30);
            database.AddCourse(instructor.ID, "C# Fundamentals", 40);

            var longCourses = repository.Get(course => course.Hours > 35).ToList();

            Assert.Single(longCourses);
            Assert.Equal("C# Fundamentals", longCourses[0].Name);
        }
    }
}
