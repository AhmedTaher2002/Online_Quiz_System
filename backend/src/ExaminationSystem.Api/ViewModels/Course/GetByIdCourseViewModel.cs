namespace ExaminationSystem.Api.ViewModels.Course
{
    public class GetByIdCourseViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; }= null!;
        public string Description { get; set; }= null!;
        public int Hours { get; set; }
        public ExaminationSystem.Application.Dtos.Instructor.GetInstructorInfoDTO Instructor { get; set; }

    }
}
