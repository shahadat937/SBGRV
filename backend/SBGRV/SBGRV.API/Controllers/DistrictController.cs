using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.District;
using SBGRV.Application.Features.Districts.Requests.Commands;
using SBGRV.Application.Features.Districts.Requests.Queries;
using SBGRV.Application.Models;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.District)]
    [ApiController]
    [Authorize]
    public class DistrictController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DistrictController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("getAll-districts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<DistrictDto>>> GetAll([FromQuery] QueryParams queryParams)
        {
            var result = await _mediator.Send(new GetDistrictListRequest { QueryParams = queryParams });
            return Ok(result);
        }

        [HttpGet("get-districtById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DistrictDto>> Get(int id)
        {
            var result = await _mediator.Send(new GetDistrictDetailRequest { Id = id });
            return Ok(result);
        }

        [HttpGet("get-selectedDistricts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DistrictDto>>> GetSelected()
        {
            var result = await _mediator.Send(new GetSelectedDistrictRequest());
            return Ok(result);
        }

        [HttpPost("save-district")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Post([FromBody] CreateDistrictDto dto)
        {
            var command = new CreateDistrictCommand { DistrictDto = dto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPut("update-district/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Put(int id, [FromBody] UpdateDistrictDto dto)
        {
            dto.Id = id;
            var command = new UpdateDistrictCommand { DistrictDto = dto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpDelete("delete-district/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteDistrictCommand { Id = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpGet("getAll-districtsByDivisionId/{divisionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<DistrictDto>>> GetAllDistrictByDivisionId(int divisionId)
        {
            var request = new GetAllDistrictByDivisionIdRequest { Division_Id = divisionId };
            var response = await _mediator.Send(request);

            if (response == null || !response.Any())
            {
                return NotFound(new { Message = $"No districts found for DivisionId {divisionId}." });
            }

            return Ok(response);
        }
    }
}