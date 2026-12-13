using ExaminationSystem.Data;
using ExaminationSystem.Models;

namespace ExaminationSystem.Repositories
{
    public class InstructorRepository:GeneralRepository<Instructor>
    {
        public InstructorRepository(Context context) : base(context)
        {
        }
    }
}
