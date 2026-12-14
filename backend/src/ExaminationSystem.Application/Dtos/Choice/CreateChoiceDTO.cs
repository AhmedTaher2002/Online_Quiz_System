namespace ExaminationSystem.Application.Dtos.Choice
{
    public class CreateChoiceDTO
    {
        public string Text { get; set; }= null!;
        public bool IsCorrect { get; set; }
        public int QuestionId { get; set; }

    }
}
