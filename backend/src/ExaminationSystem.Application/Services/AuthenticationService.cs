using ExaminationSystem.Application.Dtos.Auth;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        #region Repositories

        private readonly IStudentRepository _studentRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly ITokenGenerator _tokenGenerator;
        private readonly IPasswordService _passwordService;

        public AuthenticationService(
            IStudentRepository studentRepository,
            IInstructorRepository instructorRepository,
            ITokenGenerator tokenGenerator,
            IPasswordService passwordService)
        {
            _studentRepository = studentRepository;
            _instructorRepository = instructorRepository;
            _tokenGenerator = tokenGenerator;
            _passwordService = passwordService;
        }

        #endregion

        #region Authentication

        // Login using Email or Username
        public async Task<ResponseViewModel<string>> Login(LoginDTO dto)
        {
            // Try to find student
            var student = await _studentRepository
                .Get(s => (s.Email == dto.EmailOrUsername || s.Username == dto.EmailOrUsername) && !s.IsDeleted)
                .FirstOrDefaultAsync();

            if (student != null)
            {
                if (!await VerifyStudentPasswordAsync(student, dto.Password))
                    return new FailResponseViewModel<string>("Invalid email/username or password for student.",ErrorCode.StudentInvalidCredentials);

                var token = _tokenGenerator.CreateToken(student.ID, student.FullName, student.Role.ToString());
                return new SuccessResponseViewModel<string>(token);
            }

            // Try to find instructor
            var instructor = await _instructorRepository
                .Get(i => (i.Email == dto.EmailOrUsername || i.Username == dto.EmailOrUsername) && !i.IsDeleted)
                .FirstOrDefaultAsync();

            if (instructor != null)
            {
                if (!await VerifyInstructorPasswordAsync(instructor, dto.Password))
                    return new FailResponseViewModel<string>(
                        "Invalid email/username or password for instructor.",
                        ErrorCode.InstructorInvalidCredentials
                    );

                var token = _tokenGenerator.CreateToken(instructor.ID, instructor.FullName, instructor.Role.ToString());
                return new SuccessResponseViewModel<string>(token);
            }

            return new FailResponseViewModel<string>(
                "No user found with the provided email or username.",
                ErrorCode.UserNotFound
            );
        }

        /// <summary>
        /// Verifies the password against the stored hash. Accounts created before hashing was
        /// introduced still hold the plain password; the first successful sign-in upgrades them.
        /// </summary>
        private async Task<bool> VerifyStudentPasswordAsync(Student student, string password)
        {
            if (_passwordService.Verify(student.PasswordHash, password))
            {
                return true;
            }

            if (student.PasswordHash != password)
            {
                return false;
            }

            student.PasswordHash = _passwordService.Hash(password);
            await _studentRepository.UpdateAsync(student);
            return true;
        }

        private async Task<bool> VerifyInstructorPasswordAsync(Instructor instructor, string password)
        {
            if (_passwordService.Verify(instructor.PasswordHash, password))
            {
                return true;
            }

            if (instructor.PasswordHash != password)
            {
                return false;
            }

            instructor.PasswordHash = _passwordService.Hash(password);
            await _instructorRepository.UpdateAsync(instructor);
            return true;
        }

        #endregion
    }
}
