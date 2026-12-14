using System.Collections.Generic;
using ExaminationSystem.Application.Common;
using ExaminationSystem.Application.Dtos.Auth;
using ExaminationSystem.Application.Dtos.Choice;
using ExaminationSystem.Application.Dtos.Course;
using ExaminationSystem.Application.Dtos.Exam;
using ExaminationSystem.Application.Dtos.Instructor;
using ExaminationSystem.Application.Dtos.Other;
using ExaminationSystem.Application.Dtos.Question;
using ExaminationSystem.Application.Dtos.Student;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Application.Abstractions
{
    public interface IInstructorService

    {
        Task<ResponseViewModel<IEnumerable<GetAllInstructorsDTO>>> GetAll();
        Task<ResponseViewModel<GetInstructorByIdDTO>> GetByID(int id);
        Task<ResponseViewModel<IEnumerable<GetAllInstructorsDTO>>> Get(int? id, string? name, string? username, string? email);
        Task<ResponseViewModel<bool>> Create(CreateInstructorDTO dto);
        Task<ResponseViewModel<bool>> Update(int id, UpdateInstructorDTO dto);
        Task<ResponseViewModel<bool>> SoftDelete(int instructorId);
        Task<ResponseViewModel<IEnumerable<GetAllCoursesDTO>>> GeTCoursesForInstructor(int instructorId);
        Task<ResponseViewModel<IEnumerable<GetAllStudentsDTO>>> GetStudentsInCourse(int courseId);
        Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetQuestionsForInstructor(int instructorId);
        Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetQuestionsByExam(int examId);
        Task<ResponseViewModel<IEnumerable<GetStudentAnswersDTO>>> GetStudentAnswers(StudentExamDTO studentExamDTO);
        Task<ResponseViewModel<bool>> AssignStudentToCourse(StudentCourseDTO studentCourseDTO);
        Task<ResponseViewModel<bool>> AssignStudentToExam(StudentExamDTO studentExamDTO);
        Task<ResponseViewModel<bool>> AssignExamToCourse(CourseExamDTO courseExamDTO);
        Task<ResponseViewModel<bool>> AddQuestionToExam(ExamQuestionDTO examQuestionDTO);
        Task<ResponseViewModel<bool>> RemoveQuestionFromExam(ExamQuestionDTO examQuestionDTO);
    }
}
