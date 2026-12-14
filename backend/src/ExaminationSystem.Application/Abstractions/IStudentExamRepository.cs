using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IStudentExamRepository
    {
        IQueryable<StudentExam> GetAll();
        IQueryable<StudentExam> Get();
        Task<StudentExam?> GetWithTracking(int studentId, int examId);
        IQueryable<StudentExam> Get(Expression<Func<StudentExam, bool>> filter);
        Task<bool> Add(StudentExam studentExam);
        Task Update(StudentExam studentExam);
        Task SoftDelete(int studentId, int examId);
        Task<bool> HardDelete(int studentId, int examId);
        bool HasFinalExam(int studentId);
        IQueryable<StudentExam> GetExamResults(int examId);
        bool IsAssigned(int studentID, int examId);
        Task<bool> IsExamTimeExpired(int studentId, int examId);
        bool IsSubmitted(int studentId, int examId);
    }
}
