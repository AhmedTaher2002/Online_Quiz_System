using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;

namespace ExaminationSystem.Infrastructure.Repositories
{
    public class StudentRepository:GeneralRepository<Student>, IStudentRepository
    {
        public StudentRepository(Context context) : base(context)
        {
        }

        public bool IsExists(string email)
        {
            return _context.Students.Any(s => s.Email == email);
        }
    }
}
