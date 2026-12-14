using ExaminationSystem.Application.Abstractions;
using AutoMapper;
using ExaminationSystem.Application.Dtos.Course;
using ExaminationSystem.Application.Dtos.Exam;
using ExaminationSystem.Application.Dtos.Other;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Api.ViewModels.Course;
using ExaminationSystem.Api.ViewModels.Exam;
using ExaminationSystem.Api.ViewModels.Other;
using ExaminationSystem.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ExaminationSystem.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CourseController : BaseController
    {
        private readonly ICourseService _courseService;

        public CourseController(IMapper mapper, ICourseService courseService) :base(mapper)
        {
            _courseService = courseService;
        }

        [HttpGet("Courses")]
        //[Authorize(Roles= "Instructor")]
        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesViewModel>>> GetAll()
        {
            var result = await _courseService.GetAll();
            return HandleResult<IEnumerable<GetAllCoursesDTO>, IEnumerable<GetAllCoursesViewModel>>(result);
        }

        [HttpGet("GetByID/{id:int}")]
        public async Task<ResponseViewModel<GetByIdCourseViewModel>> GetByID(int id)
        {
            var result = await _courseService.GetByID(id);
            return HandleResult < GetByIdCourseDTO,GetByIdCourseViewModel>(result);
        }

        [HttpGet("filter")]
        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesViewModel>>> Get(int? id, string? name,int? hours)
        {
            var result = await _courseService.Get(id, name,hours);
            return HandleResult<IEnumerable<GetAllCoursesDTO>, IEnumerable<GetAllCoursesViewModel>>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost]
        public async Task<ResponseViewModel<bool>> Create([FromBody] CreateCourseDTO dto)
        {
            var result = await _courseService.Create(dto);
            return HandleResult<bool,bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPut("Update{id}")]
        public async Task<ResponseViewModel<bool>> Update(int id, [FromBody] UpdateCourseDTO dto)
        {
            var result = await _courseService.Update(id, dto);
            return HandleResult<bool, bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpDelete("{id}")]
        public async Task<ResponseViewModel<bool>> SoftDelete(int id)
        {
            var result = await _courseService.SoftDelete(id);
            return HandleResult<bool, bool>(result);
        }

        [HttpGet("{courseId}/students")]
        public async Task<ResponseViewModel<IEnumerable<StudentCourseViewModel>>> GetStudentsInCourse(int courseId)
        {
            var students = await _courseService.GetStudentsInCourse(courseId);
            return HandleResult<IEnumerable<StudentCourseDTO>, IEnumerable<StudentCourseViewModel>>(students);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("{courseId}/AssignInstructor/{instructorId}")]
        public async Task<ResponseViewModel<bool>> AssignInstructorToCourse(int courseId, int instructorId)
        {
            var result = await _courseService.AssignInstructorToCourse(courseId, instructorId);
            return HandleResult<bool, bool>(result);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("{courseId}/AssignExam/{examId}")]
        public async Task<ResponseViewModel<bool>> AssignExamToCourse(int courseId, int examId)
        {
            var result = await _courseService.AssignExamToCourse(courseId, examId);
            return HandleResult<bool, bool>(result);
        }

        [HttpGet("{courseId}/exams")]
        public async Task<ResponseViewModel<IEnumerable<GetAllExamsViewModel>>> GetExamsForCourse(int courseId)
        {
            var result = await _courseService.GetExamsForCourse(courseId);
            return HandleResult<IEnumerable<GetAllExamsDTO>, IEnumerable<GetAllExamsViewModel>>(result);
        }
    }
}
