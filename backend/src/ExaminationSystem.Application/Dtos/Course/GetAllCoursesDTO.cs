using ExaminationSystem.Application.Dtos.Instructor;
using System.Collections;

namespace ExaminationSystem.Application.Dtos.Course
{
    public class GetAllCoursesDTO
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Hours { get; set; }
        public Instructor.GetInstructorInfoDTO Instructor { get; set; }
    }
}
