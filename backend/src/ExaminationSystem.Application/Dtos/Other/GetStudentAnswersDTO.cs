using ExaminationSystem.Application.Dtos.Choice;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Dtos.Other
{
    public class GetStudentAnswersDTO
    {
        public string Text { get; set; } = null!;
        public QuestionLevel Level { get; set; }
        public int SelectedChoiceId { get; set; }
        public IEnumerable<GetChoiceByIdDTO> GetChoiceByIdDTO { get; set; }= new HashSet<GetChoiceByIdDTO>();
    }
}
