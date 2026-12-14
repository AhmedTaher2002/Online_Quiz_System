using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IStudentRepository : IGeneralRepository<Student>
    {
        bool IsExists(string email);
    }
}
