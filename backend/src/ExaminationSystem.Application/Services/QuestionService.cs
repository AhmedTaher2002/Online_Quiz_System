using ExaminationSystem.Application.Abstractions;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExaminationSystem.Application.Dtos.Instructor;
using ExaminationSystem.Application.Dtos.Question;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Common;
using Microsoft.EntityFrameworkCore;
using PredicateExtensions;
using System.Linq.Expressions;

namespace ExaminationSystem.Application.Services
{
    public class QuestionService : IQuestionService
    {
        #region Repositories & Mapper

        private readonly IQuestionRepository _questionRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly IMapper _mapper;

        public QuestionService(IMapper mapper, IQuestionRepository questionRepository, IInstructorRepository instructorRepository)
        {
            _mapper = mapper;
            _questionRepository = questionRepository;
            _instructorRepository = instructorRepository;
        }

        #endregion

        #region Question CRUD

        // Get all questions
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetAll()
        {
            var questions = _questionRepository.GetAll();
            var result = await questions.ProjectTo<GetAllQuestionsDTO>(_mapper.ConfigurationProvider).ToListAsync();

            return result.Any()
                ? new SuccessResponseViewModel<IEnumerable<GetAllQuestionsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("No questions found in the system.", ErrorCode.QuestionNotFound);
        }

        // Get question by ID
        public async Task<ResponseViewModel<GetQuestionByIdDTO>> GetByID(int id)
        {
            if (!_questionRepository.IsExists(id))
                return new FailResponseViewModel<GetQuestionByIdDTO>("Question ID does not exist.", ErrorCode.InvalidQuestionId);

            var question = _questionRepository.Get(q => q.ID == id).Include(q => q.Choices);
            var result = await question.ProjectTo<GetQuestionByIdDTO>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();

            return result != null
                ? new SuccessResponseViewModel<GetQuestionByIdDTO>(result)
                : new FailResponseViewModel<GetQuestionByIdDTO>("Question could not be retrieved.", ErrorCode.QuestionNotFound);
        }

        // Filter questions dynamically
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> Get(int? id, string? text, QuestionLevel? level)
        {
            var predicate = QuestionPredicateBuilder(id, text, level);
            var questions = _questionRepository.Get(predicate);
            var result = await questions.ProjectTo<GetAllQuestionsDTO>(_mapper.ConfigurationProvider).ToListAsync();

            return result.Any()
                ? new SuccessResponseViewModel<IEnumerable<GetAllQuestionsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("No matching questions found.", ErrorCode.QuestionNotFound);
        }

        // Create a new question
        public async Task<ResponseViewModel<bool>> Create(CreateQuestionDTO dto)
        {
            var question = _mapper.Map<Question>(dto);
            await _questionRepository.AddAsync(question);

            return question != null
                ? new SuccessResponseViewModel<bool>(true)
                : new FailResponseViewModel<bool>("Failed to create question.", ErrorCode.QuestionNotCreated);
        }

        // Update an existing question
        public async Task<ResponseViewModel<bool>> Update(int id, UpdateQuestionDTO dto)
        {
            if (!_questionRepository.IsExists(id))
                return new FailResponseViewModel<bool>("Question ID does not exist.", ErrorCode.InvalidQuestionId);

            var question = await _questionRepository.GetByIDWithTracking(id);
            if (question is null)
                return new FailResponseViewModel<bool>("Question ID does not exist.", ErrorCode.InvalidQuestionId);

            if (!string.IsNullOrWhiteSpace(dto.Text) && dto.Text != "string")
                question.Text = dto.Text;

            if (dto.Level != default)
                question.Level = dto.Level;

            question.UpdatedDate = DateTime.Now;
            await _questionRepository.UpdateAsync(question);

            return new SuccessResponseViewModel<bool>(true);
        }

        // Soft delete a question
        public async Task<ResponseViewModel<bool>> SoftDelete(int questionId)
        {
            if (!_questionRepository.IsExists(questionId))
                return new FailResponseViewModel<bool>("Question ID does not exist.", ErrorCode.InvalidQuestionId);

            await _questionRepository.SoftDeleteAsync(questionId);
            return new SuccessResponseViewModel<bool>(true);
        }

        #endregion

        #region Instructor Questions

        // Get all questions created by an instructor
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetInstructorQuestions(int instructorId)
        {
            if (!_instructorRepository.IsExists(instructorId))
                return new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("Instructor ID does not exist.", ErrorCode.InvalidInstructorId);

            var questions = _questionRepository.Get(q => q.InstructorId == instructorId);
            var result = await questions.ProjectTo<GetAllQuestionsDTO>(_mapper.ConfigurationProvider).ToListAsync();

            return result.Any()
                ? new SuccessResponseViewModel<IEnumerable<GetAllQuestionsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("No questions found for this instructor.", ErrorCode.QuestionNotFound);
        }

        // Get questions by difficulty level
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetByLevel(QuestionLevel level)
        {
            var questions = _questionRepository.Get(q => q.Level == level);
            var result = await questions.ProjectTo<GetAllQuestionsDTO>(_mapper.ConfigurationProvider).ToListAsync();

            return result.Any()
                ? new SuccessResponseViewModel<IEnumerable<GetAllQuestionsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("No questions found for the selected difficulty level.", ErrorCode.QuestionNotFound);
        }

        #endregion

        #region Private Helpers

        // Dynamic predicate for filtering questions
        private Expression<Func<Question, bool>> QuestionPredicateBuilder(int? id, string? text, QuestionLevel? level)
        {
            var predicate = PredicateExtensions.PredicateExtensions.Begin<Question>(true);

            if (id.HasValue) predicate = predicate.And(q => q.ID == id.Value);
            if (!string.IsNullOrEmpty(text)) predicate = predicate.And(q => q.Text.Contains(text));
            if (level.HasValue) predicate = predicate.And(q => q.Level == level.Value);

            return predicate;
        }

        #endregion
    }
}
