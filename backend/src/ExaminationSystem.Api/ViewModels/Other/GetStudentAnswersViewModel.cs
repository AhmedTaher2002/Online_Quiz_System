using ExaminationSystem.Application.Dtos.Choice;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Api.ViewModels.Other
{
    public class GetStudentAnswersViewModel    {
        public string Text { get; set; }=null!;
        public QuestionLevel Level { get; set; }
        public int SelectedChoiceId { get; set; }
        public IEnumerable<GetChoiceByIdDTO> GetChoiceByIdDTO { get; set; }=new HashSet<GetChoiceByIdDTO>();

    }
}
