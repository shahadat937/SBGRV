using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.DTOS.User;
using SBGRV.Application.Models.Identity;

namespace SBGRV.API.Controllers
{
    [Authorize]
    [Route(SBGRVRoutePrefix.AspNetUsers)]
    [ApiController]
    
    public class AspNetUsersController : ControllerBase
    {

        private readonly IUserService _userService;
        public AspNetUsersController(IUserService userService)
        {

            _userService = userService;
        }
        [HttpGet]
        [Route("getAllUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        {
            var result = await _userService.GetAllUser();
            return Ok(result);
        }

        // ✅ New Endpoint: Get user by email
        [HttpGet]
        [Route("getUserByEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> GetUserByEmail([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest(new { Message = "Email is required." });

            var user = await _userService.GetUserByEmail(email);

            if (user == null)
                return NotFound(new { Message = $"User with email '{email}' not found." });

            return Ok(user);
        }
    }

}

