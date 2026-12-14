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
    public interface IExamService

    {
        Task<ResponseViewModel<IEnumerable<GetAllExamsDTO>>> GetAll();
        Task<ResponseViewModel<GetExamByIdDTO>> GetByID(int id);
        Task<ResponseViewModel<IEnumerable<GetAllExamsDTO>>> Get(int? id, string? title, ExamType? type);
        Task<ResponseViewModel<bool>> Create(CreateExamDTO dto);
        Task<ResponseViewModel<bool>> Update(int id, UpdateExamDTO dto);
        Task<ResponseViewModel<bool>> SoftDelete(int examId);
        ResponseViewModel<IEnumerable<GetAllQuestionsDTO>> GetExamQuestions(int examId);
        Task<ResponseViewModel<bool>> AssignQuestion(ExamQuestionDTO examQuestionDTO);
        Task<ResponseViewModel<bool>> EvaluateAllExams(int examId);
    }
}
