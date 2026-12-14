using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IStudentCourseRepository
    {
        IQueryable<StudentCourse> GetAll();
        Task<StudentCourse?> GetbyID(int studentId, int courseId);
        IQueryable<StudentCourse> GetByStudentCourses(int studentId);
        Task<StudentCourse?> GetWithTracking(StudentCourse studentCourse);
        Task<StudentCourse?> Get(Expression<Func<StudentCourse, bool>> filter);
        IQueryable<StudentCourse> Get(int? studentId, int? courseId);
        Task Add(StudentCourse studentCourse);
        Task Update(StudentCourse studentCourse);
        Task SoftDelete(StudentCourse studentCourse);
        Task HardDelete(StudentCourse studentCourse);
        IQueryable<StudentCourse> GetStudentsByCourse(int courseId);
        bool IsAssigned(int studentId, int courseId);
    }
}
