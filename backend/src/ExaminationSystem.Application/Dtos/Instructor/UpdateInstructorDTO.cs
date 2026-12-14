using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Dtos.Instructor
{
    public class UpdateInstructorDTO
    {
        public string Name { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
    }
}
