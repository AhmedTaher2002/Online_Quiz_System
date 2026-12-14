namespace ExaminationSystem.Api.ViewModels.Choice
{
    public class CreateChoiceViewModel
    {
        public string Text { get; set; }= null!;
        public bool IsCorrect { get; set; }
        public int QuestionId { get; set; }
    }
}
