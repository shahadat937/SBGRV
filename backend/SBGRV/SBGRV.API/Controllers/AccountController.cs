using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.DTOS.User;
using SBGRV.Application.Models.Identity;
using SBGRV.Identity.Services;

namespace SBGRV.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authenticationService;
        private readonly IMediator _mediator;
        public AccountController(IAuthService authenticationService, IMediator mediator)
        {
            _authenticationService = authenticationService;
            _mediator = mediator;
        }
        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<AuthResponse>> Login(AuthRequest request)
        {
            return Ok(await _authenticationService.Login(request));
        }
        [HttpPost]
        [Route("refresh")]
        public async Task<ActionResult> refresh([FromBody] TokenRequest tokenRequest)
        {
            var response = await _authenticationService.GetAccessTokenFromRefreshToken(tokenRequest.PreviousToken, tokenRequest.RefreshToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("register")]
        public async Task<ActionResult<RegistrationResponse>> Register(RegistrationRequest request)
        {
            return Ok(await _authenticationService.Register(request));
        }

        [HttpPost]
        [Route("verifyToken")]
        public async Task<ActionResult<BaseCommandResponse>> VerifyToken([FromBody] VerifyTokenRequest request)
        {
            return Ok(await _authenticationService.VerifyToken(request));
        }
       
        [HttpPut]
        [Route("update-user/{id}")]
        public async Task<ActionResult<BaseCommandResponse>> UpdateUser(UpdateUserRequest request)
        {
            return Ok(await _authenticationService.UpdateUser(request));
        }
    }
}
