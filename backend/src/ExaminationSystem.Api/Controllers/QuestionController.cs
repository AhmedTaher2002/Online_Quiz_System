using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Domain.Enums;
using AutoMapper;
using ExaminationSystem.Application.Dtos.Question;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Api.ViewModels.Question;
using ExaminationSystem.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Instructor,Admin")]
    [Route("api/[controller]")]
    public class QuestionController : BaseController
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IMapper mapper, IQuestionService questionService) : base(mapper)
        {
            _questionService = questionService;
        }

        [HttpGet]
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsViewModel>>> GetAll()
        {
            var result = await _questionService.GetAll();
            return HandleResult<IEnumerable<GetAllQuestionsDTO>, IEnumerable<GetAllQuestionsViewModel>>(result);
        }

        [HttpGet("{id}")]
        public async Task<ResponseViewModel<GetQuestionByIdViewModel>> GetByID(int id)
        {
            var result = await _questionService.GetByID(id);
            return HandleResult<GetQuestionByIdDTO, GetQuestionByIdViewModel>(result);
        }

        [HttpGet("filter")]
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsViewModel>>> Get(int? id, string? text, int? level)
        {
            var result = await _questionService.Get(id, text, (QuestionLevel?)level);
            return HandleResult<IEnumerable<GetAllQuestionsDTO>, IEnumerable<GetAllQuestionsViewModel>>(result);
        }

        [HttpPost]
        public async Task<ResponseViewModel<bool>> Create([FromBody] CreateQuestionViewModel vm)
        {
            var result = await _questionService.Create(_mapper.Map<CreateQuestionDTO>(vm));
            return HandleResult<bool, bool>(result);
        }

        [HttpPut("{id}")]
        public async Task<ResponseViewModel<bool>> Update(int id, [FromBody] UpdateQuestionViewModel vm)
        {
            var result = await _questionService.Update(id, _mapper.Map<UpdateQuestionDTO>(vm));
            return HandleResult<bool, bool>(result);
        }

        [HttpDelete("{id}")]
        public async Task<ResponseViewModel<bool>> SoftDelete(int id)
        {
            var result = await _questionService.SoftDelete(id);
            return HandleResult<bool, bool>(result);
        }

        [HttpGet("instructor/{instructorId}")]
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsViewModel>>> GetInstructorQuestions(int instructorId)
        {
            var result = await _questionService.GetInstructorQuestions(instructorId);
            return HandleResult<IEnumerable<GetAllQuestionsDTO>, IEnumerable<GetAllQuestionsViewModel>>(result);
        }

        [HttpGet("level/{level}")]
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsViewModel>>> GetByLevel(int level)
        {
            var result = await _questionService.GetByLevel((QuestionLevel)level);
            return HandleResult<IEnumerable<GetAllQuestionsDTO>, IEnumerable<GetAllQuestionsViewModel>>(result);
        }
    }
}
