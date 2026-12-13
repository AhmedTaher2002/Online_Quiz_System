using ExaminationSystem.Data;
using ExaminationSystem.Models;

namespace ExaminationSystem.Repositories
{
    public class StudentRepository:GeneralRepository<Student>
    {
        public StudentRepository(Context context) : base(context)
        {
        }

        internal bool IsExists(string email)
        {
            return _context.Students.Any(s => s.Email == email);
        }
    }
}
