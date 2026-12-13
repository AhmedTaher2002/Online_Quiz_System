using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repositories
{
    public class ExamRepository : GeneralRepository<Exam>
    {
        public ExamRepository(Context context) : base(context)
        {
        }

        public IQueryable<Exam> GetExamsByCourse(int courseId)
        {
            var exams = _context.Exams
                .Where(e => e.CourseId == courseId && !e.IsDeleted)
                .AsQueryable();
            return exams;
        }
    }
}
