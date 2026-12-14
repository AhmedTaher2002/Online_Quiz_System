using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Api.ViewModels.Exam
{
    public class GetAllExamsViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; } = null!;
        public ExamType Type { get; set; }
        public int CourseId { get; set; }
    }
}