using AutoMapper;
using ExaminationSystem.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Api.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        protected readonly IMapper _mapper;

        protected BaseController(IMapper mapper)
        {
            _mapper = mapper;
        }

        protected bool IsStaff => User.IsInRole("Instructor") || User.IsInRole("Admin");

        protected int? CurrentUserId
        {
            get
            {
                var value = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(value, out var id) ? id : null;
            }
        }

        /// <summary>Staff can read any student; a student can only read his own record.</summary>
        protected bool CanAccessStudent(int studentId) => IsStaff || CurrentUserId == studentId;

        protected ResponseViewModel<TDistination> HandleResult<TSourse, TDistination>(ResponseViewModel<TSourse> result)
        {
            if (!result.IsSuccess)
            {
                return new FailResponseViewModel<TDistination>(
                    result.Message,
                    result.IsError
                );
            }

            var data = _mapper.Map<TDistination>(result.Data);
            return new SuccessResponseViewModel<TDistination>(data);
        }
    }
}
