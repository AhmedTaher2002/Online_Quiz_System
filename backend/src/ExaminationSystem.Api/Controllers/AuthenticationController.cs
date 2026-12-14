using ExaminationSystem.Application.Abstractions;
using AutoMapper;
using ExaminationSystem.Application.Dtos.Auth;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Application.Common;
using ExaminationSystem.Api.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Api.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/auth")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IMapper _mapper;

        public AuthenticationController(IMapper mapper, IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
            _mapper = mapper;
        }

        // Student login using Email or Username
        [HttpPost("login")]
        public async Task<ResponseViewModel<string>> StudentLogin( LoginViewModel vm)
        {
            return await _authenticationService.Login(_mapper.Map<LoginDTO>(vm));
        }

    }
}
