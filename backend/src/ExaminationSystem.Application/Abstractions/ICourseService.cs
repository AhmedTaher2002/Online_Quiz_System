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
    public interface ICourseService

    {
        Task<ResponseViewModel<IEnumerable<GetAllCoursesDTO>>> GetAll();
        Task<ResponseViewModel<GetByIdCourseDTO>> GetByID(int id);
        Task<ResponseViewModel<IEnumerable<GetAllCoursesDTO>>> Get(int? courseID, string? courseName, int? courseHours);
        Task<ResponseViewModel<bool>> Create(CreateCourseDTO courseDTO);
        Task<ResponseViewModel<bool>> Update(int courseId, UpdateCourseDTO courseDTO);
        Task<ResponseViewModel<bool>> SoftDelete(int courseId);
        Task<ResponseViewModel<IEnumerable<StudentCourseDTO>>> GetStudentsInCourse(int courseId);
        Task<ResponseViewModel<bool>> AssignInstructorToCourse(int courseId, int instructorId);
        Task<ResponseViewModel<bool>> AssignExamToCourse(int courseID, int examID);
        Task<ResponseViewModel<IEnumerable<GetAllExamsDTO>>> GetExamsForCourse(int courseId);
        Task<ResponseViewModel<bool>> SoftDeleteAllExamsFromCourse(int courseID);
    }
}
