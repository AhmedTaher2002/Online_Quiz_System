using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExaminationSystem.Application.Dtos.Course;
using ExaminationSystem.Application.Dtos.Exam;
using ExaminationSystem.Application.Dtos.Instructor;
using ExaminationSystem.Application.Dtos.Other;
using ExaminationSystem.Application.Dtos.Question;
using ExaminationSystem.Application.Dtos.Student;
using ExaminationSystem.Domain;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Common;
using Microsoft.EntityFrameworkCore;
using PredicateExtensions;
using System.Linq.Expressions;

namespace ExaminationSystem.Application.Services
{
    public class InstructorService : IInstructorService
    {
        #region Repositories & Mapper
        private readonly IInstructorRepository _instructorRepository;
        private readonly IExamRepository _examRepository;
        private readonly IQuestionRepository _questionRepository;
        private readonly IExamQuestionRepository _examQuestionRepository;
        private readonly IStudentAnswerRepository _studentAnswerRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentExamRepository _studentExamRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IStudentCourseRepository _studentCourseRepository;
        private readonly IPasswordService _passwordService;
        private readonly IMapper _mapper;
        #endregion

        #region Constructor
        public InstructorService(IMapper mapper, IInstructorRepository instructorRepository, IExamRepository examRepository, IQuestionRepository questionRepository, IExamQuestionRepository examQuestionRepository, IStudentRepository studentRepository, ICourseRepository courseRepository, IStudentCourseRepository studentCourseRepository, IStudentAnswerRepository studentAnswerRepository, IStudentExamRepository studentExamRepository, IPasswordService passwordService)
        {
            _passwordService = passwordService;
            _studentExamRepository = studentExamRepository;
            _mapper = mapper;
            _instructorRepository = instructorRepository;
            _examRepository = examRepository;
            _questionRepository = questionRepository;
            _examQuestionRepository = examQuestionRepository;
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
            _studentCourseRepository = studentCourseRepository;
            _studentAnswerRepository = studentAnswerRepository;
        }
        #endregion

        #region Instructor Operations
        public async Task<ResponseViewModel<IEnumerable<GetAllInstructorsDTO>>> GetAll()
        {
            var instructors = _instructorRepository.GetAll();
            var result = await instructors.ProjectTo<GetAllInstructorsDTO>(_mapper.ConfigurationProvider)
                                          .AsNoTracking().ToListAsync();
            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllInstructorsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllInstructorsDTO>>("No instructors found", ErrorCode.InstructorNotFound);
        }

        public async Task<ResponseViewModel<GetInstructorByIdDTO>> GetByID(int id)
        {
            if (!_instructorRepository.IsExists(id))
                return new FailResponseViewModel<GetInstructorByIdDTO>("Instructor ID does not exist", ErrorCode.InvalidInstructorId);

            var instructor = await _instructorRepository.GetByID(id)
                .ProjectTo<GetInstructorByIdDTO>(_mapper.ConfigurationProvider)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return (instructor != null)
                ? new SuccessResponseViewModel<GetInstructorByIdDTO>(instructor)
                : new FailResponseViewModel<GetInstructorByIdDTO>("Instructor details could not be retrieved", ErrorCode.InstructorNotFound);
        }

        public Task<ResponseViewModel<IEnumerable<GetAllInstructorsDTO>>> Get(int? id, string? name, string? username, string? email)
        {
            var predicate = InstructorPredicateBuilder(id, name, username, email);
            var instructors = _instructorRepository.Get(predicate);
            var result = instructors.ProjectTo<GetAllInstructorsDTO>(_mapper.ConfigurationProvider).AsNoTracking();

            return (result != null && result.Any())
                ? Task.FromResult<ResponseViewModel<IEnumerable<GetAllInstructorsDTO>>>(new SuccessResponseViewModel<IEnumerable<GetAllInstructorsDTO>>(result))
                : Task.FromResult<ResponseViewModel<IEnumerable<GetAllInstructorsDTO>>>(new FailResponseViewModel<IEnumerable<GetAllInstructorsDTO>>("No instructors matched the given criteria", ErrorCode.InstructorNotFound));
        }

        public async Task<ResponseViewModel<bool>> Create(CreateInstructorDTO dto)
        {
            var instructor = _mapper.Map<Instructor>(dto);
            instructor.PasswordHash = _passwordService.Hash(dto.PasswordHash);
            await _instructorRepository.AddAsync(instructor);
            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> Update(int id, UpdateInstructorDTO dto)
        {
            if (!_instructorRepository.IsExists(id))
                return new FailResponseViewModel<bool>("Instructor ID does not exist", ErrorCode.InvalidInstructorId);

            var instructor = await _instructorRepository.GetByIDWithTracking(id);
            if (instructor is null)
                return new FailResponseViewModel<bool>("Instructor ID does not exist", ErrorCode.InvalidInstructorId);

            if (!string.IsNullOrWhiteSpace(dto.Name) && dto.Name != "string")
                instructor.FullName = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Username) && dto.Username != "string")
            {
                if (await _instructorRepository.Get(i => i.Username == dto.Username && i.ID != id).AnyAsync())
                    return new FailResponseViewModel<bool>("Username is already taken", ErrorCode.InstructorNotUpdated);

                instructor.Username = dto.Username;
            }

            if (!string.IsNullOrWhiteSpace(dto.PasswordHash) && dto.PasswordHash != "string")
                instructor.PasswordHash = _passwordService.Hash(dto.PasswordHash);

            instructor.UpdatedDate = DateTime.Now;
            await _instructorRepository.UpdateAsync(instructor);

            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> SoftDelete(int instructorId)
        {
            if (!_instructorRepository.IsExists(instructorId))
                return new FailResponseViewModel<bool>("Instructor ID does not exist", ErrorCode.InvalidInstructorId);

            await _instructorRepository.SoftDeleteAsync(instructorId);
            return new SuccessResponseViewModel<bool>(true);
        }
        #endregion

        #region Courses & Students
        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesDTO>>> GeTCoursesForInstructor(int instructorId)
        {
            var courses = _courseRepository.Get(c => c.InstructorId == instructorId);
            var result = courses.ProjectTo<GetAllCoursesDTO>(_mapper.ConfigurationProvider).AsNoTracking().ToList();

            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllCoursesDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllCoursesDTO>>("No courses found for this instructor", ErrorCode.CourseNotFound);
        }

        public async Task<ResponseViewModel<IEnumerable<GetAllStudentsDTO>>> GetStudentsInCourse(int courseId)
        {
            if (!_courseRepository.IsExists(courseId))
                return new FailResponseViewModel<IEnumerable<GetAllStudentsDTO>>("Course ID does not exist", ErrorCode.InvalidCourseId);

            var student = _studentCourseRepository.Get(null, courseId)
                                                  .Where(sc => !sc.IsDeleted)
                                                  .Include(sc => sc.Student)
                                                  .Select(sc => sc.Student)
                                                  .AsNoTracking();
            var result = student.ProjectTo<GetAllStudentsDTO>(_mapper.ConfigurationProvider).AsNoTracking().ToList();

            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllStudentsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllStudentsDTO>>("No students enrolled in this course", ErrorCode.StudentNotFound);
        }
        #endregion

        #region Questions & Exams
        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetQuestionsForInstructor(int instructorId)
        {
            if (!_instructorRepository.IsExists(instructorId))
                return new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("Instructor ID does not exist", ErrorCode.InvalidInstructorId);

            var questions = _questionRepository.Get(i => i.InstructorId == instructorId && !i.IsDeleted);
            var result = questions.ProjectTo<GetAllQuestionsDTO>(_mapper.ConfigurationProvider).AsNoTracking().ToList();

            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllQuestionsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("No questions found for this instructor", ErrorCode.QuestionNotFound);
        }

        public async Task<ResponseViewModel<IEnumerable<GetAllQuestionsDTO>>> GetQuestionsByExam(int examId)
        {
            if (!_examRepository.IsExists(examId))
                return new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("Exam ID does not exist", ErrorCode.InvalidExamId);

            var examQuestions = _examQuestionRepository.GetQuestionsByExam(examId);
            var result = _mapper.Map<IEnumerable<GetAllQuestionsDTO>>(examQuestions);

            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllQuestionsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllQuestionsDTO>>("No questions assigned to this exam", ErrorCode.QuestionNotFound);
        }

        public async Task<ResponseViewModel<IEnumerable<GetStudentAnswersDTO>>> GetStudentAnswers(StudentExamDTO studentExamDTO)
        {
            var result = _studentAnswerRepository.Get(studentExamDTO.StudentId, studentExamDTO.ExamId)
                                                 .Include(a => a.Question)
                                                 .Include(a => a.SelectedChoice)
                                                 .AsNoTracking();

            var studentAnswer = await result.ProjectTo<GetStudentAnswersDTO>(_mapper.ConfigurationProvider).ToListAsync();
            return studentAnswer.Any()
                ? new SuccessResponseViewModel<IEnumerable<GetStudentAnswersDTO>>(studentAnswer)
                : new FailResponseViewModel<IEnumerable<GetStudentAnswersDTO>>("No answers submitted by this student", ErrorCode.StudentNotSubmittedExam);
        }

        public async Task<ResponseViewModel<bool>> AssignStudentToCourse(StudentCourseDTO studentCourseDTO)
        {
            if (!_studentRepository.IsExists(studentCourseDTO.StudentId))
                return new FailResponseViewModel<bool>("Student ID does not exist", ErrorCode.StudentNotFound);
            if (!_courseRepository.IsExists(studentCourseDTO.CourseId))
                return new FailResponseViewModel<bool>("Course ID does not exist", ErrorCode.InvalidCourseId);
            if (_studentCourseRepository.IsAssigned(studentCourseDTO.StudentId, studentCourseDTO.CourseId))
                return new FailResponseViewModel<bool>("Student already assigned to this course", ErrorCode.StudentAlreadyEnrolled);

            await _studentCourseRepository.Add(_mapper.Map<StudentCourse>(studentCourseDTO));
            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> AssignStudentToExam(StudentExamDTO studentExamDTO)
        {
            if (!_studentRepository.IsExists(studentExamDTO.StudentId))
                return new FailResponseViewModel<bool>("Student ID does not exist", ErrorCode.StudentNotFound);
            if (!_examRepository.IsExists(studentExamDTO.ExamId))
                return new FailResponseViewModel<bool>("Exam ID does not exist", ErrorCode.InvalidExamId);
            if (_studentExamRepository.IsAssigned(studentExamDTO.StudentId, studentExamDTO.ExamId))
                return new FailResponseViewModel<bool>("Student already assigned to this exam", ErrorCode.StudentNotAssignedToExam);

            await _studentExamRepository.Add(new StudentExam
            {
                StudentId = studentExamDTO.StudentId,
                ExamId = studentExamDTO.ExamId
            });

            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> AssignExamToCourse(CourseExamDTO courseExamDTO)
        {
            if (!_courseRepository.IsExists(courseExamDTO.CourseId))
                return new FailResponseViewModel<bool>("Course ID does not exist", ErrorCode.InvalidCourseId);
            if (!_examRepository.IsExists(courseExamDTO.ExamId))
                return new FailResponseViewModel<bool>("Exam ID does not exist", ErrorCode.InvalidExamId);

            var exam = await _examRepository.GetByIDWithTracking(courseExamDTO.ExamId);
            exam.CourseId = courseExamDTO.CourseId;
            await _examRepository.UpdateAsync(exam);
            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> AddQuestionToExam(ExamQuestionDTO examQuestionDTO)
        {
            if (!_examRepository.IsExists(examQuestionDTO.ExamId))
                return new FailResponseViewModel<bool>("Exam ID does not exist", ErrorCode.InvalidExamId);
            if (!_questionRepository.IsExists(examQuestionDTO.QuestionId))
                return new FailResponseViewModel<bool>("Question ID does not exist", ErrorCode.InvalidQuestionId);
            if (_examQuestionRepository.IsAssigned(examQuestionDTO.ExamId, examQuestionDTO.QuestionId))
                return new FailResponseViewModel<bool>("Question already assigned to this exam", ErrorCode.QuestionAlreadyAssigned);

            var examQuestion = _mapper.Map<ExamQuestion>(examQuestionDTO);
            await _examQuestionRepository.Add(examQuestion);
            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> RemoveQuestionFromExam(ExamQuestionDTO examQuestionDTO)
        {
            if (!_examQuestionRepository.IsAssigned(examQuestionDTO.ExamId, examQuestionDTO.QuestionId))
                return new FailResponseViewModel<bool>("Question not assigned to this exam", ErrorCode.QuestionNotAssignedToExam);

            await _examQuestionRepository.SoftDelete(examQuestionDTO.ExamId, examQuestionDTO.QuestionId);
            return new SuccessResponseViewModel<bool>(true);
        }
        #endregion

        #region Predicate Builder
        private Expression<Func<Instructor, bool>> InstructorPredicateBuilder(int? id, string? name, string? username, string? email)
        {
            var predicate = PredicateExtensions.PredicateExtensions.Begin<Instructor>(true);
            if (id.HasValue) predicate = predicate.And(i => i.ID == id.Value);
            if (!string.IsNullOrEmpty(name)) predicate = predicate.And(i => i.FullName.Contains(name));
            if (!string.IsNullOrEmpty(email)) predicate = predicate.And(i => i.Email.Contains(email));
            if (!string.IsNullOrEmpty(username)) predicate = predicate.And(i => i.Username.Contains(username));
            return predicate;
        }
        #endregion
    }
}
