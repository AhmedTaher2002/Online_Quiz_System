using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;

namespace ExaminationSystem.Infrastructure.Repositories
{
    public class QuestionRepository:GeneralRepository<Question>, IQuestionRepository
    {
        public QuestionRepository(Context context) : base(context)
        {
        }
        
    }
}
