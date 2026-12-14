using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Application.Dtos.Exam
{
    public class UpdateExamDTO
    {
        public string Title { get; set; }= null!;   
        public ExamType Type { get; set; }
        public int CourseId { get; set; }
        public int NumberOfQuestions { get; set; }
    }
}
