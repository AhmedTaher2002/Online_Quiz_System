using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Api.ViewModels.Exam
{
    public class CreateExamViewModel
    {
        public string Title { get; set; }= null!;
        public ExamType Type { get; set; }
        public int CourseId { get; set; }
        public int NumberOfQuestions { get; set; }
    }
}
