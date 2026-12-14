using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IExamQuestionRepository
    {
        Task<ExamQuestion?> Get(int examId, int quetionId);
        IQueryable<ExamQuestion> GetWithTracking();
        Task<bool> Add(ExamQuestion examQuestion);
        Task<bool> Update(ExamQuestion examQuestion);
        Task SoftDelete(int examId, int questionId);
        Task HardDelete(int examId, int questionId);
        IEnumerable<ExamQuestion> GetQuestionsByExam(int examId);
        bool IsAssigned(int examId, int questionId);
        bool RemoveQuestion(int examId, int questionId);
        Task RemoveAllQuestionsFromExam(int examId);
    }
}
