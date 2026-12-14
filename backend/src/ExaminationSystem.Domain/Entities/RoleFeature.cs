using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Domain
{
    public class RoleFeature:BaseModel
    {
        public Role Role { get; set; }
        public Feature Feature { get; set; }
    }
}
