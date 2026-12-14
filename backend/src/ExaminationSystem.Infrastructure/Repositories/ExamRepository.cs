using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Infrastructure.Repositories
{
    public class ExamRepository : GeneralRepository<Exam>, IExamRepository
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
