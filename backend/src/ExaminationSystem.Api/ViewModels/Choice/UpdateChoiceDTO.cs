namespace ExaminationSystem.Api.ViewModels.Choice
{
    public class UpdateChoiceViewModel
    {
        public string? Text { get; set; }
        public bool IsCorrect { get; set; }
        public int QuestionId{ get; set; }
    }
}
