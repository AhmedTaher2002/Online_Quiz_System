using ExaminationSystem.Domain;
using ExaminationSystem.Api.ViewModels.Instructor;

namespace ExaminationSystem.Api.ViewModels.Course
{
    public class GetAllCoursesViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Hours { get; set; }
        public GetInstuctorInfoViewModel Instructor { get; set; }=new GetInstuctorInfoViewModel();
    }
}
