using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Domain.Enums;
using AutoMapper;
using ExaminationSystem.Application.Dtos.Exam;
using ExaminationSystem.Application.Dtos.Other;
using ExaminationSystem.Application.Dtos.Question;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Api.ViewModels.Exam;
using ExaminationSystem.Api.ViewModels.Other;
using ExaminationSystem.Api.ViewModels.Question;
using ExaminationSystem.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ExamController : BaseController
    {
        private readonly IExamService _examService;

        public ExamController(IMapper mapper, IExamService examService) : base(mapper)
        {
            _examService = examService;
        }

        [HttpGet]
        public async Task<ResponseViewModel<IEnumerable<GetAllExamsViewModel>>> GetAll()
        {
            var result = await _examService.GetAll();
            return HandleResult<IEnumerable<GetAllExamsDTO>, IEnumerable<GetAllExamsViewModel>>(result);
        }

        [HttpGet("{id}")]
        public async Task<ResponseViewModel<GetExamByIdViewModel>> GetByID(int id)
        {
            var result = await _examService.GetByID(id);
            return HandleResult<GetExamByIdDTO, GetExamByIdViewModel>(result);
        }

        [HttpGet("filter")]
        public async Task<ResponseViewModel<IEnumerable<GetAllExamsViewModel>>> Get(int? id, string? title, int? type)
        {
            var result = await _examService.Get(id, title, (ExamType?)type);
            return HandleResult<IEnumerable<GetAllExamsDTO>, IEnumerable<GetAllExamsViewModel>>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost]
        public async Task<ResponseViewModel<bool>> Create([FromBody] CreateExamViewModel vm)
        {
            var result = await _examService.Create(_mapper.Map<CreateExamDTO>(vm));
            return HandleResult<bool,bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPut("{id}")]
        public async Task<ResponseViewModel<bool>> Update(int id, [FromBody] UpdateExamViewModel vm)
        {
            var result = await _examService.Update(id, _mapper.Map<UpdateExamDTO>(vm));
            return HandleResult<bool, bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpDelete("{id}")]
        public async Task<ResponseViewModel<bool>> SoftDelete(int id)
        {
            var result = await _examService.SoftDelete(id);
            return HandleResult<bool, bool>(result);
        }

        [HttpGet("{examId}/questions")]
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsViewModel>>> GetExamQuestions(int examId)
        {
            var result = _examService.GetExamQuestions(examId);
            return HandleResult<IEnumerable<GetAllQuestionsDTO>, IEnumerable<GetAllQuestionsViewModel>>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("assign-question")]
        public async Task<ResponseViewModel<bool>> AssignQuestion([FromBody] ExamQuestionViewModel vm)
        {
            var result = await _examService.AssignQuestion(_mapper.Map<ExamQuestionDTO>(vm));
            return HandleResult<bool, bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("{examId}/evaluate")]
        public async Task<ResponseViewModel<bool>> EvaluateAllExams(int examId)
        {
            var result = await _examService.EvaluateAllExams(examId);
            return HandleResult<bool, bool>(result);
        }
    }
}
