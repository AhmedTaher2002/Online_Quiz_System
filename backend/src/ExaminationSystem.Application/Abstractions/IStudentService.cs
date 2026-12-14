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
    public interface IStudentService

    {
        Task<ResponseViewModel<IEnumerable<GetAllStudentsDTO>>> GetAll();
        Task<ResponseViewModel<GetStudentByIdDTO>> GetByID(int id);
        Task<ResponseViewModel<IEnumerable<GetAllStudentsDTO>>> Get(int? id, string? name, string? email);
        Task<ResponseViewModel<bool>> Create(CreateStudentDTO dto);
        Task<ResponseViewModel<bool>> Update(int studentID, UpdateStudentDTO dto);
        Task<ResponseViewModel<bool>> SoftDelete(int studentId);
        Task<ResponseViewModel<bool>> EnrollInCourse(StudentCourseDTO studentCourseDTO);
        Task<ResponseViewModel<bool>> SoftDeleteStudentFromCourse(StudentCourseDTO studentCourseDTO);
        Task<ResponseViewModel<IEnumerable<GetAllCoursesDTO>>> GetCoursesForStudent(int studentId);
        Task<ResponseViewModel<bool>> StartExam(StudentExamDTO dto);
        Task<ResponseViewModel<bool>> SubmitAnswers(List<StudentAnswerDTO> answers);
        Task<ResponseViewModel<IEnumerable<GetExamsForStudentDTO>>> GetExamsForStudent(int studentId);
    }
}
