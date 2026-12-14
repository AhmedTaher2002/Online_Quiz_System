namespace ExaminationSystem.Domain
{
    public class Student : User
    {
        public ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
        public ICollection<StudentExam> StudentExams { get; set; } = new HashSet<StudentExam>();
    }
} 