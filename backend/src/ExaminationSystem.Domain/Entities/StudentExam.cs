using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.Domain
{
    public class StudentExam : BaseModel
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        public decimal Score { get; set; }

        public DateTime SubmissionTime { get; set; }

        public bool IsSubmitted { get; set; }
        public ICollection<StudentAnswer> Answers { get; set; } = new HashSet<StudentAnswer>();
        public DateTime StartedTime { get; internal set; }

        /// <summary>Marks the attempt as started; a second start is refused by the caller.</summary>
        public void Start(DateTime startedAt)
        {
            StartedTime = startedAt;
            IsSubmitted = false;
        }

    }
} 