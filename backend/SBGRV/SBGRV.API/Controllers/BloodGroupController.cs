using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Features.BloodGroups.Requests.Commands;
using SBGRV.Application.Features.BloodGroups.Requests.Queries;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.BloodGroup)]
    [ApiController]
    [Authorize]
    public class BloodGroupController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<BloodGroupController> _logger;

        public BloodGroupController(IMediator mediator, ILogger<BloodGroupController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        [Route("get-bloodGroups")]
        public async Task<ActionResult<List<BloodGroupDto>>> Get([FromQuery] QueryParams queryParams)
        {
            var BloodGroups = await _mediator.Send(new GetBloodGroupListRequest { QueryParams = queryParams });
            return Ok(BloodGroups);
        }

        [HttpGet]
        [Route("get-bloodGroupDetail/{id}")]
        public async Task<ActionResult<BloodGroupDto>> Get(int id)
        {
            var BloodGroups = await _mediator.Send(new GetBloodGroupDetailRequest { BloodGroupId = id });
            return Ok(BloodGroups);
        }

        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [Route("save-bloodGroup")]
        public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreateBloodGroupDto bloodGroup)
        {
            _logger.LogInformation("Received request to save blood group: {@BloodGroup}", bloodGroup);

            try
            {
                var command = new CreateBloodGroupCommand { BloodGroupDto = bloodGroup };
                var response = await _mediator.Send(command);

                _logger.LogInformation("Blood group saved successfully with response: {@Response}", response);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving blood group: {@BloodGroup}", bloodGroup);
                return BadRequest(new { Message = "An error occurred while saving blood group.", Error = ex.Message });
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        [Route("update-bloodGroup/{id}")]
        public async Task<ActionResult> Put([FromBody] BloodGroupDto BloodGroup)
        {
            var command = new UpdateBloodGroupCommand { BloodGroupDto = BloodGroup };
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        [Route("delete-bloodGroup/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteBloodGroupCommand { BloodGroupId = id };
            await _mediator.Send(command);
            return NoContent();
        }


        [HttpGet]
        [Route("get-selectedBloodGroups")]
        public async Task<ActionResult<List<SelectedModel>>> GetSelectedBloodGroup()
        {
            var bloodgroup = await _mediator.Send(new GetSelectedBloodGroupRequest { });
            return Ok(bloodgroup);
        }
    }
}
