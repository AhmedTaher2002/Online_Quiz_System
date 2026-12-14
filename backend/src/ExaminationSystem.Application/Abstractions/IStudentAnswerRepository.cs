using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IStudentAnswerRepository
    {
        IQueryable<StudentAnswer> GetAll();
        IQueryable<StudentAnswer> Get(int studentId, int examId);
        Task<StudentAnswer?> GetWithTracking(int studentId, int examId);
        Task AddOrUpdate(StudentAnswer answer);
        IEnumerable<StudentAnswer> GetAnswersByStudentExam(int studentId, int examId);
        int CountCorrectAnswers(int studentId, int examId);
    }
}
