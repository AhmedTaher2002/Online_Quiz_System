namespace ExaminationSystem.Api.ViewModels.Student
{
    public class CreateStudentViewModel
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
    }
}
