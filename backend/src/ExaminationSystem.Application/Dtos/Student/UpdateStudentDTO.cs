namespace ExaminationSystem.Application.Dtos.Student
{
    /// <summary>
    /// Every field is optional: only the supplied values are applied.
    /// </summary>
    public class UpdateStudentDTO
    {
        public int StudentId { get; set; }

        public string? Name { get; set; }

        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? PasswordHash { get; set; }
    }
}
