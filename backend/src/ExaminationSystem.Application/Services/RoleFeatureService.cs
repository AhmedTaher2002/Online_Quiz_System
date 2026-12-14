using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Common;

namespace ExaminationSystem.Application.Services
{
    public class RoleFeatureService : IRoleFeatureService
    {
        #region Repositories & Context

        private readonly IRoleFeatureRepository _roleFeatureRepository;

        public RoleFeatureService(IRoleFeatureRepository roleFeatureRepository)
        {
            _roleFeatureRepository = roleFeatureRepository;
        }

        #endregion

        #region Role-Feature Management

        // Assign a feature to a role
        public async Task<ResponseViewModel<bool>> AssignFeatureToRole(Role role, Feature feature)
        {
            if (_roleFeatureRepository.IsExists(role, feature))
            {
                return new FailResponseViewModel<bool>("This role already has the specified feature assigned.",ErrorCode.RoleAlreadyHasFeature
                );
            }

            await _roleFeatureRepository.AddAsync(role, feature);
            return new SuccessResponseViewModel<bool>(true);
        }

        // Remove a feature from a role
        public async Task<ResponseViewModel<bool>> RemoveFeatureFromRole(Role role, Feature feature)
        {
            if (!_roleFeatureRepository.IsExists(role, feature))
            {
                return new FailResponseViewModel<bool>(
                    "This role does not have the specified feature assigned.",ErrorCode.RoleDoesNotHaveFeature);
            }

            await _roleFeatureRepository.SoftDeleteAsync(role, feature);
            return new SuccessResponseViewModel<bool>(true);
        }

        #endregion
    }
}
