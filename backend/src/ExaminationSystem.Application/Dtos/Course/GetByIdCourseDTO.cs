namespace ExaminationSystem.Application.Dtos.Course
{
    public class GetByIdCourseDTO
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Hours { get; set; }
        public Instructor.GetInstructorInfoDTO Instructor { get; set; }
    }
}
