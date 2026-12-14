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
    public interface IChoiceService

    {
        Task<ResponseViewModel<IEnumerable<GetAllChoicesDTO>>> GetAll();
        Task<ResponseViewModel<GetChoiceByIdDTO>> GetByID(int id);
        Task<ResponseViewModel<bool>> Create(CreateChoiceDTO dto);
        Task<ResponseViewModel<bool>> Update(int id, UpdateChoiceDTO dto);
        Task<ResponseViewModel<bool>> SoftDelete(int choiceId);
        Task<ResponseViewModel<IEnumerable<GetAllChoicesDTO>>> GetChoiceForQuestionID(int questionId);
    }
}
