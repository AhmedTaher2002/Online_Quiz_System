using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;

namespace ExaminationSystem.Infrastructure.Repositories
{
    public class InstructorRepository:GeneralRepository<Instructor>, IInstructorRepository
    {
        public InstructorRepository(Context context) : base(context)
        {
        }
    }
}
