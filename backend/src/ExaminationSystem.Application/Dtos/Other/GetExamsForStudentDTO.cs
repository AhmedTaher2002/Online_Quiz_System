using ExaminationSystem.Application.Dtos.Exam;

namespace ExaminationSystem.Application.Dtos.Other
{
    public class GetExamsForStudentDTO
    {
        public string Name {  get; set; }= null!;
        public string StudentId { get; set; } = null!;

        public IEnumerable<GetAllExamsDTO> getAllExamsDTO { get; set; }= new HashSet<GetAllExamsDTO>();
    }
}
