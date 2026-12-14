using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Application.Dtos.Question
{
    public class GetQuestionByIdDTO
    {
        public int ID { get; set; }
        public string Text { get; set; }=null!;
        public QuestionLevel Level { get; set; }
    }
}
