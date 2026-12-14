using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Application.Dtos.Question
{
    public class CreateQuestionDTO
    {
        public string Text { get; set; }= null!;
        public QuestionLevel Level { get; set; }
        public int InstructorId { get; set; }
    }
}
