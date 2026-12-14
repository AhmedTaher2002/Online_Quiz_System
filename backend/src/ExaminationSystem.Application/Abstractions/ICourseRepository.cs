using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface ICourseRepository : IGeneralRepository<Course>
    {
        Task<bool> IsExist(string courseName);
        Task<Course> GetCourseWithExams(int courseID);
    }
}
