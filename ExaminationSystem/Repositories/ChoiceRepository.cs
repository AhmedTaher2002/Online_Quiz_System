using ExaminationSystem.Data;
using ExaminationSystem.DTOs.Choice;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repositories
{
    public class ChoiceRepository:GeneralRepository<Choice>
    {
        public ChoiceRepository(Context context) : base(context)
        {
        }

        internal async Task<bool> IsChoiceBelongsToQuestion(int choiceId, int questionId)
        {
            return await _context.Choices.AnyAsync(c=>c.ID ==choiceId && c.QuestionId==questionId);           
        }

        internal bool IsExists(string text,int questionId)
        {
            return _context.Choices.Any(c => c.Text ==text && c.QuestionId == questionId && !c.IsDeleted);
        }

        internal bool IsExistsExcept(string text, int questionId, int choiceId)
        {
            return _context.Choices.Any(c => c.Text == text && c.QuestionId == questionId && c.ID != choiceId && !c.IsDeleted);
        }
    }
}
