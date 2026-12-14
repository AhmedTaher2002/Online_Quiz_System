using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Application.Dtos.Choice;
using ExaminationSystem.Domain;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Infrastructure.Repositories
{
    public class ChoiceRepository:GeneralRepository<Choice>, IChoiceRepository
    {
        public ChoiceRepository(Context context) : base(context)
        {
        }

        public async Task<bool> IsChoiceBelongsToQuestion(int choiceId, int questionId)
        {
            return await _context.Choices.AnyAsync(c=>c.ID ==choiceId && c.QuestionId==questionId);           
        }

        public bool IsExists(string text,int questionId)
        {
            return _context.Choices.Any(c => c.Text ==text && c.QuestionId == questionId && !c.IsDeleted);
        }

        public bool IsExistsExcept(string text, int questionId, int choiceId)
        {
            return _context.Choices.Any(c => c.Text == text && c.QuestionId == questionId && c.ID != choiceId && !c.IsDeleted);
        }
    }
}
