using AutoMapper;
using ExaminationSystem.DTOs.Course;
using ExaminationSystem.DTOs.Other;
using ExaminationSystem.DTOs.Student;
using ExaminationSystem.Services;
using ExaminationSystem.ViewModels.Course;
using ExaminationSystem.ViewModels.Exam;
using ExaminationSystem.ViewModels.Other;
using ExaminationSystem.ViewModels.Response;
using ExaminationSystem.ViewModels.Student;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ExaminationSystem.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class StudentController : BaseController
    {
        private readonly StudentService _studentService;

        public StudentController(IMapper mapper, StudentService studentService) : base(mapper)
        {
            _studentService = studentService;
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpGet]
        public async Task<ResponseViewModel<IEnumerable<GetAllStudentsViewModel>>> GetAll()
        {
            var result = await _studentService.GetAll();
            return HandleResult<IEnumerable<GetAllStudentsDTO>, IEnumerable<GetAllStudentsViewModel>>(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseViewModel<GetStudentByIdViewModel>>> GetByID(int id)
        {
            if (!CanAccessStudent(id))
            {
                return Forbid();
            }

            var result = await _studentService.GetByID(id);
            return HandleResult<GetStudentByIdDTO, GetStudentByIdViewModel>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpGet("filter")]
        public async Task<ResponseViewModel<IEnumerable<GetAllStudentsViewModel>>> Get(int? id, string? name, string? email)
        {
            var result = await _studentService.Get(id, name, email);
            return HandleResult<IEnumerable<GetAllStudentsDTO>, IEnumerable<GetAllStudentsViewModel>>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost]
        public async Task<ResponseViewModel<bool>> Create([FromBody] CreateStudentDTO dto)
        {
            var result = await _studentService.Create(dto);
            return HandleResult<bool,bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPut("{id}")]
        public async Task<ResponseViewModel<bool>> Update(int id, [FromBody] UpdateStudentDTO dto)
        {
            var result = await _studentService.Update(id, dto);
            return HandleResult<bool,bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpDelete("{id}")]
        public async Task<ResponseViewModel<bool>> SoftDelete(int id)
        {
            var result = await _studentService.SoftDelete(id);
            return HandleResult<bool,bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("enroll")]
        public async Task<ResponseViewModel<bool>> EnrollInCourse([FromBody] StudentCourseViewModel vm)
        {
            var result = await _studentService.EnrollInCourse(_mapper.Map<StudentCourseDTO>(vm));
            return HandleResult<bool, bool>(result);
        }

        [HttpPost("exam/start")]
        public async Task<ActionResult<ResponseViewModel<bool>>> StartExam([FromBody] StudentExamViewModel vm)
        {
            if (!CanAccessStudent(vm.StudentId))
            {
                return Forbid();
            }

            var result = await _studentService.StartExam(_mapper.Map<StudentExamDTO>(vm));
            return HandleResult<bool, bool>(result);
        }

        [HttpPost("exam/submit")]
        public async Task<ActionResult<ResponseViewModel<bool>>> SubmitAnswers([FromBody] List<StudentAnswerViewModel> answers)
        {
            if (answers.Any(answer => !CanAccessStudent(answer.StudentId)))
            {
                return Forbid();
            }

            var result = await _studentService.SubmitAnswers(_mapper.Map<List<StudentAnswerDTO>>(answers));
            return HandleResult<bool, bool>(result);
        }

        [HttpGet("{studentId}/courses")]
        public async Task<ActionResult<ResponseViewModel<IEnumerable<GetAllCoursesViewModel>>>> GetCoursesForStudent(int studentId)
        {
            if (!CanAccessStudent(studentId))
            {
                return Forbid();
            }

            var result = await _studentService.GetCoursesForStudent(studentId);
            return HandleResult<IEnumerable<GetAllCoursesDTO>,IEnumerable<GetAllCoursesViewModel>>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpDelete("course/remove")]
        public async Task<ResponseViewModel<bool>> SoftDeleteStudentFromCourse([FromBody] StudentCourseViewModel vm)
        {
            var result = await _studentService.SoftDeleteStudentFromCourse(_mapper.Map<StudentCourseDTO>(vm));
            return HandleResult<bool, bool>(result);
        }

        [HttpGet("{studentId}/exams")]
        public async Task<ActionResult<ResponseViewModel<IEnumerable<GetExamsForStudentViewModel>>>> GetExamsForStudent(int studentId)
        {
            if (!CanAccessStudent(studentId))
            {
                return Forbid();
            }

            var result = await _studentService.GetExamsForStudent(studentId);
            return HandleResult<IEnumerable<GetExamsForStudentDTO>, IEnumerable<GetExamsForStudentViewModel>>(result);
        }
    }
}
