namespace ExaminationSystem.Api.ViewModels.Student
{
    public class GetStudentByIdViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
