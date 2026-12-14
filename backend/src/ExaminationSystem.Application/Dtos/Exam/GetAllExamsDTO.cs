using ExaminationSystem.Domain.Enums;
namespace ExaminationSystem.Application.Dtos.Exam
{
    public class GetAllExamsDTO
    {
        public int ID { get; set; }
        public string Title { get; set; }= null!;
        public ExamType Type { get; set; }
        public int CourseId { get; set; }
    }
}
