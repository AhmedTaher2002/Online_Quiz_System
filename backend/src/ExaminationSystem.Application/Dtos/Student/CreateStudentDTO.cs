namespace ExaminationSystem.Application.Dtos.Student
{
    public class CreateStudentDTO
    {
        public string Name { get; set; }= null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Username { get; set; } = null!;

    }
}
