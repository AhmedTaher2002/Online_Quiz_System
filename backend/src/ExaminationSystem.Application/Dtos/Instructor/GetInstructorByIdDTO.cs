namespace ExaminationSystem.Application.Dtos.Instructor
{
    public class GetInstructorByIdDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }= null!;
        public string Email { get; set; } = null!;
        public string Username { get; set; } = null!;

    }
}
