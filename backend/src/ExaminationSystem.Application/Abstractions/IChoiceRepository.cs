using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IChoiceRepository : IGeneralRepository<Choice>
    {
        Task<bool> IsChoiceBelongsToQuestion(int choiceId, int questionId);
        bool IsExists(string text, int questionId);
        bool IsExistsExcept(string text, int questionId, int choiceId);
    }
}
