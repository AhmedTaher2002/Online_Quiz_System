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
    public interface IQuestionService

    {
        Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetAll();
        Task<ResponseViewModel<GetQuestionByIdDTO>> GetByID(int id);
        Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> Get(int? id, string? text, QuestionLevel? level);
        Task<ResponseViewModel<bool>> Create(CreateQuestionDTO dto);
        Task<ResponseViewModel<bool>> Update(int id, UpdateQuestionDTO dto);
        Task<ResponseViewModel<bool>> SoftDelete(int questionId);
        Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetInstructorQuestions(int instructorId);
        Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetByLevel(QuestionLevel level);
    }
}
