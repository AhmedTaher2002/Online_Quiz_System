using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Infrastructure.Repositories
{
    public class CourseRepository : GeneralRepository<Course>, ICourseRepository
    {
        public CourseRepository(Context context) : base(context)
        {
        }
        public Task<bool> IsExist(string courseName)
        {
            var course = _context.Courses.AnyAsync(c => c.Name == courseName && !c.IsDeleted);
            return course;
        }
        public async Task<Course> GetCourseWithExams(int courseID)
        {
            var res = await _context.Courses.Include(c => c.Exams).Where(c => c.ID == courseID).FirstOrDefaultAsync();
            return res;
        }
     }
}
