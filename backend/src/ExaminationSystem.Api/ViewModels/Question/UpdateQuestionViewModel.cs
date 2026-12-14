using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Api.ViewModels.Question
{
    public class UpdateQuestionViewModel
    {
        public string? Text { get; set; }
        public QuestionLevel Level { get; set; }
    }
}
