using System.Linq.Expressions;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IRoleFeatureRepository
    {
        Task AddAsync(Role role, Feature feature);
        Task SoftDeleteAsync(Role role, Feature feature);
        bool IsExists(Role role, Feature feature);
    }
}
