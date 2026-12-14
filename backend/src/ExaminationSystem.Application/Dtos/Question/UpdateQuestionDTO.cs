using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Application.Dtos.Question
{
    public class UpdateQuestionDTO
    {
        public int QuestionId { get; set; }
        public string Text { get; set; }=null!;
        public QuestionLevel Level { get; set; }
    }
}
