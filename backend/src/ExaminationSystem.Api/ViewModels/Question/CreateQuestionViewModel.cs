using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Api.ViewModels.Question
{
    public class CreateQuestionViewModel
    {
        public string Text { get; set; }= null!;
        public QuestionLevel Level { get; set; }
        public int InstructorId { get; set; }
    }
}
