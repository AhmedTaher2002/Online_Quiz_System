using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExaminationSystem.Application.Dtos.Course;
using ExaminationSystem.Application.Dtos.Exam;
using ExaminationSystem.Application.Dtos.Other;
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
    public class StudentService : IStudentService
    {
        #region Repositories & Mapper
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentCourseRepository _studentCourseRepository;
        private readonly IStudentExamRepository _studentExamRepository;
        private readonly IExamQuestionRepository _examQuestionRepository;
        private readonly IStudentAnswerRepository _studentAnswerRepository;
        private readonly IChoiceRepository _choiceRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IPasswordService _passwordService;
        private readonly IMapper _mapper;
        #endregion

        #region Constructor
        public StudentService(IMapper mapper, IStudentRepository studentRepository, IStudentCourseRepository studentCourseRepository, IStudentExamRepository studentExamRepository, IStudentAnswerRepository studentAnswerRepository, IExamQuestionRepository examQuestionRepository, IChoiceRepository choiceRepository, ICourseRepository courseRepository, IPasswordService passwordService)
        {
            _passwordService = passwordService;
            _mapper = mapper;
            _studentRepository = studentRepository;
            _studentCourseRepository = studentCourseRepository;
            _studentExamRepository = studentExamRepository;
            _studentAnswerRepository = studentAnswerRepository;
            _examQuestionRepository = examQuestionRepository;
            _choiceRepository = choiceRepository;
            _courseRepository = courseRepository;
        }
        #endregion

        #region Student CRUD

        public async Task<ResponseViewModel<IEnumerable<GetAllStudentsDTO>>> GetAll()
        {
            var students = _studentRepository.GetAll().AsNoTracking();
            var result = await students.ProjectTo<GetAllStudentsDTO>(_mapper.ConfigurationProvider).ToListAsync();

            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllStudentsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllStudentsDTO>>("No students found", ErrorCode.StudentNotFound);
        }

        public async Task<ResponseViewModel<GetStudentByIdDTO>> GetByID(int id)
        {
            if (!_studentRepository.IsExists(id))
                return new FailResponseViewModel<GetStudentByIdDTO>("Student ID does not exist", ErrorCode.InvalidStudentId);

            var student = _studentRepository.GetByID(id);
            var result = await student.ProjectTo<GetStudentByIdDTO>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();

            return (result != null)
                ? new SuccessResponseViewModel<GetStudentByIdDTO>(result)
                : new FailResponseViewModel<GetStudentByIdDTO>("Student not found", ErrorCode.StudentNotFound);
        }

        public async Task<ResponseViewModel<IEnumerable<GetAllStudentsDTO>>> Get(int? id, string? name, string? email)
        {
            var predicate = StudentPredicateBuilder(id, name, email);
            var students = _studentRepository.Get(predicate).AsNoTracking();
            var result = await students.ProjectTo<GetAllStudentsDTO>(_mapper.ConfigurationProvider).ToListAsync();

            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllStudentsDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllStudentsDTO>>("No students found with the specified criteria", ErrorCode.StudentNotFound);
        }

        public async Task<ResponseViewModel<bool>> Create(CreateStudentDTO dto)
        {
            if (_studentRepository.IsExists(dto.Email))
                return new FailResponseViewModel<bool>("Email already exists", ErrorCode.InvalidStudentEmail);

            var student = _mapper.Map<Student>(dto);
            student.PasswordHash = _passwordService.Hash(dto.PasswordHash);
            await _studentRepository.AddAsync(student);

            return (student != null)
                ? new SuccessResponseViewModel<bool>(true)
                : new FailResponseViewModel<bool>("Student could not be created", ErrorCode.StudentNotCreated);
        }

        public async Task<ResponseViewModel<bool>> Update(int studentID, UpdateStudentDTO dto)
        {
            if (!_studentRepository.IsExists(studentID))
                return new FailResponseViewModel<bool>("Student not found", ErrorCode.InvalidStudentId);

            var student = await _studentRepository.GetByIDWithTracking(studentID);
            if (student is null)
                return new FailResponseViewModel<bool>("Student not found", ErrorCode.InvalidStudentId);

            if (!string.IsNullOrWhiteSpace(dto.Name) && dto.Name != "string")
                student.FullName = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Username) && dto.Username != "string")
            {
                if (await _studentRepository.Get(s => s.Username == dto.Username && s.ID != studentID).AnyAsync())
                    return new FailResponseViewModel<bool>("Username is already taken", ErrorCode.StudentNotUpdated);

                student.Username = dto.Username;
            }

            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != "string")
            {
                if (await _studentRepository.Get(s => s.Email == dto.Email && s.ID != studentID).AnyAsync())
                    return new FailResponseViewModel<bool>("Email is already taken", ErrorCode.StudentNotUpdated);

                student.Email = dto.Email;
            }

            if (!string.IsNullOrWhiteSpace(dto.PasswordHash) && dto.PasswordHash != "string")
                student.PasswordHash = _passwordService.Hash(dto.PasswordHash);

            student.UpdatedDate = DateTime.Now;
            await _studentRepository.UpdateAsync(student);

            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> SoftDelete(int studentId)
        {
            if (!_studentRepository.IsExists(studentId))
                return new FailResponseViewModel<bool>("Student not found", ErrorCode.InvalidStudentId);

            await _studentRepository.SoftDeleteAsync(studentId);
            return new SuccessResponseViewModel<bool>(true);
        }

        #endregion

        #region Course Enrollment

        public async Task<ResponseViewModel<bool>> EnrollInCourse(StudentCourseDTO studentCourseDTO)
        {
            if (!_studentRepository.IsExists(studentCourseDTO.StudentId))
                return new FailResponseViewModel<bool>("Student not found", ErrorCode.InvalidStudentId);
            if (!_courseRepository.IsExists(studentCourseDTO.CourseId))
                return new FailResponseViewModel<bool>("Course not found", ErrorCode.InvalidCourseId);
            if (_studentCourseRepository.IsAssigned(studentCourseDTO.StudentId, studentCourseDTO.CourseId))
                return new FailResponseViewModel<bool>("Student already assigned to this course", ErrorCode.StudentAlreadyAssignedToCourse);

            await _studentCourseRepository.Add(_mapper.Map<StudentCourse>(studentCourseDTO));
            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> SoftDeleteStudentFromCourse(StudentCourseDTO studentCourseDTO)
        {
            if (!_studentCourseRepository.IsAssigned(studentCourseDTO.StudentId, studentCourseDTO.CourseId))
                return new FailResponseViewModel<bool>("Student not assigned to this course", ErrorCode.StudentNotAssignedToCourse);

            await _studentCourseRepository.SoftDelete(_mapper.Map<StudentCourse>(studentCourseDTO));
            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesDTO>>> GetCoursesForStudent(int studentId)
        {
            if (!_studentRepository.IsExists(studentId))
                return new FailResponseViewModel<IEnumerable<GetAllCoursesDTO>>("Student not found", ErrorCode.InvalidStudentId);

            var courses = _studentCourseRepository.GetByStudentCourses(studentId)
                                                  .Include(sc => sc.Course)
                                                  .Select(sc => sc.Course);
            var result = await courses.ProjectTo<GetAllCoursesDTO>(_mapper.ConfigurationProvider).ToListAsync();

            return (result != null && result.Any())
                ? new SuccessResponseViewModel<IEnumerable<GetAllCoursesDTO>>(result)
                : new FailResponseViewModel<IEnumerable<GetAllCoursesDTO>>("No courses found for this student", ErrorCode.CourseNotFound);
        }

        #endregion

        #region Exam Management

        public async Task<ResponseViewModel<bool>> StartExam(StudentExamDTO dto)
        {
            var studentExam = await _studentExamRepository.GetWithTracking(dto.StudentId, dto.ExamId);
            if (studentExam == null)
                return new FailResponseViewModel<bool>("Student not assigned to exam", ErrorCode.StudentNotAssignedToCourse);
            if (studentExam.StartedTime != default)
                return new FailResponseViewModel<bool>("Exam already started", ErrorCode.StudentStartedExam);
            if (studentExam.Exam.Type == ExamType.Final && _studentExamRepository.HasFinalExam(dto.StudentId))
                return new FailResponseViewModel<bool>("Student already took final exam", ErrorCode.StudentAlreadyTookFinalExam);

            studentExam.Start(DateTime.UtcNow);
            await _studentExamRepository.Update(studentExam);

            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<bool>> SubmitAnswers(List<StudentAnswerDTO> answers)
        {
            foreach (var answer in answers)
            {
                var result = await SubmitAnswer(answer);
                if (!result.IsSuccess) return result;
            }

            return new SuccessResponseViewModel<bool>(true);
        }

        public async Task<ResponseViewModel<IEnumerable<GetExamsForStudentDTO>>> GetExamsForStudent(int studentId)
        {
            if (!_studentRepository.IsExists(studentId))
                return new FailResponseViewModel<IEnumerable<GetExamsForStudentDTO>>("Student not found", ErrorCode.InvalidStudentId);

            var exams = await _studentExamRepository.Get(se => se.StudentId == studentId && !se.IsDeleted)
                                             .Include(se => se.Exam)
                                             .Include(se => se.Student)
                                             .Where(se => !se.Exam.IsDeleted)
                                             .ToListAsync();
            var result = _mapper.Map<List<GetExamsForStudentDTO>>(exams);

            return new SuccessResponseViewModel<IEnumerable<GetExamsForStudentDTO>>(result);
        }

        #endregion

        #region Private Helpers

        private Expression<Func<Student, bool>> StudentPredicateBuilder(int? id, string? name, string? email)
        {
            var predicate = PredicateExtensions.PredicateExtensions.Begin<Student>(true);
            if (id.HasValue) predicate = predicate.And(s => s.ID == id.Value);
            if (!string.IsNullOrEmpty(name)) predicate = predicate.And(s => s.FullName.Contains(name));
            if (!string.IsNullOrEmpty(email)) predicate = predicate.And(s => s.Email.Contains(email));
            return predicate;
        }

        private async Task<ResponseViewModel<bool>> CheckExamTime(StudentExam studentExam)
        {
            var endTime = studentExam.StartedTime.AddMinutes(studentExam.Exam.DurationMinutes);
            if (DateTime.UtcNow <= endTime)
                return new SuccessResponseViewModel<bool>(true);

            await AutoSubmitExam(studentExam);
            return new FailResponseViewModel<bool>("Exam time expired — exam auto submitted", ErrorCode.ExamTimeExpired);
        }

        private async Task AutoSubmitExam(StudentExam studentExam)
        {
            if (studentExam.IsSubmitted) return;

            int correct = _studentAnswerRepository.CountCorrectAnswers(studentExam.StudentId, studentExam.ExamId);
            int total = _studentAnswerRepository.GetAnswersByStudentExam(studentExam.StudentId, studentExam.ExamId).Count();

            studentExam.Score = total == 0 ? 0 : (decimal)correct / total * 100;
            studentExam.IsSubmitted = true;

            await _studentExamRepository.Update(studentExam);
        }

        private async Task<ResponseViewModel<bool>> SubmitAnswer(StudentAnswerDTO dto)
        {
            var studentExam = await _studentExamRepository.GetWithTracking(dto.StudentId, dto.ExamId);

            if (studentExam == null)
                return new FailResponseViewModel<bool>("Student not assigned to exam", ErrorCode.StudentNotAssignedToCourse);
            if (studentExam.StartedTime == default)
                return new FailResponseViewModel<bool>("Exam not started", ErrorCode.ExamNotStarted);
            if (studentExam.IsSubmitted)
                return new FailResponseViewModel<bool>("Exam already submitted", ErrorCode.ExamAlreadySubmitted);

            var timeCheck = await CheckExamTime(studentExam);
            if (!timeCheck.IsSuccess) return timeCheck;

            if (!_examQuestionRepository.IsAssigned(dto.ExamId, dto.QuestionId))
                return new FailResponseViewModel<bool>("Question not part of exam", ErrorCode.InvalidQuestion);
            if (!await _choiceRepository.IsChoiceBelongsToQuestion(dto.SelectedChoiceId, dto.QuestionId))
                return new FailResponseViewModel<bool>("Invalid choice selected", ErrorCode.InvalidChoice);

            await _studentAnswerRepository.AddOrUpdate(_mapper.Map<StudentAnswer>(dto));
            return new SuccessResponseViewModel<bool>(true);
        }

        #endregion
    }
}
