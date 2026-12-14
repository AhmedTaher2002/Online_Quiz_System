using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IExamRepository : IGeneralRepository<Exam>
    {
        IQueryable<Exam> GetExamsByCourse(int courseId);
    }
}
