using ExaminationSystem.Application.Dtos.Auth;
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
    public class AuthenticationServiceTests
    {
        private static AuthenticationService CreateService(TestDatabase database)
        {
            var options = new JwtOptions { Key = new string('k', 64), DurationInMinutes = 60 };
            return new AuthenticationService(
                new StudentRepository(database.Context),
                new InstructorRepository(database.Context),
                new JwtTokenGenerator(options),
                database.PasswordService);
        }

        [Fact]
        public async Task Login_returns_not_found_for_an_unknown_user()
        {
            using var database = new TestDatabase();
            var service = CreateService(database);

            var result = await service.Login(new LoginDTO { EmailOrUsername = "nobody", Password = "x" });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.UserNotFound, result.IsError);
        }

        [Fact]
        public async Task Login_rejects_a_wrong_student_password()
        {
            using var database = new TestDatabase();
            database.AddStudent();
            var service = CreateService(database);

            var result = await service.Login(new LoginDTO { EmailOrUsername = "yara.hassan", Password = "wrong" });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.StudentInvalidCredentials, result.IsError);
        }

        [Fact]
        public async Task Login_accepts_a_student_by_email_and_by_username()
        {
            using var database = new TestDatabase();
            var student = database.AddStudent();
            var service = CreateService(database);

            var byUsername = await service.Login(new LoginDTO { EmailOrUsername = "yara.hassan", Password = "Passw0rd!" });
            var byEmail = await service.Login(new LoginDTO { EmailOrUsername = student.Email, Password = "Passw0rd!" });

            Assert.True(byUsername.IsSuccess);
            Assert.False(string.IsNullOrWhiteSpace(byUsername.Data));
            Assert.True(byEmail.IsSuccess);
        }

        [Fact]
        public async Task Login_accepts_an_instructor()
        {
            using var database = new TestDatabase();
            database.AddInstructor();
            var service = CreateService(database);

            var result = await service.Login(new LoginDTO { EmailOrUsername = "mona.adel", Password = "Passw0rd!" });

            Assert.True(result.IsSuccess);
            Assert.False(string.IsNullOrWhiteSpace(result.Data));
        }

        [Fact]
        public async Task Login_upgrades_a_plain_text_password_on_first_sign_in()
        {
            using var database = new TestDatabase();
            var student = database.AddStudent();
            database.SetStudentPasswordPlainText(student.ID, "legacy-pass");
            var service = CreateService(database);

            var result = await service.Login(new LoginDTO { EmailOrUsername = "yara.hassan", Password = "legacy-pass" });

            Assert.True(result.IsSuccess);
            var stored = database.Context.Students.Single(s => s.ID == student.ID);
            Assert.NotEqual("legacy-pass", stored.PasswordHash);
            Assert.True(database.PasswordService.Verify(stored.PasswordHash, "legacy-pass"));
        }

        [Fact]
        public async Task Login_ignores_soft_deleted_users()
        {
            using var database = new TestDatabase();
            var student = database.AddStudent();
            var repository = new StudentRepository(database.Context);
            await repository.SoftDeleteAsync(student.ID);
            var service = CreateService(database);

            var result = await service.Login(new LoginDTO { EmailOrUsername = "yara.hassan", Password = "Passw0rd!" });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.UserNotFound, result.IsError);
        }
    }
}
