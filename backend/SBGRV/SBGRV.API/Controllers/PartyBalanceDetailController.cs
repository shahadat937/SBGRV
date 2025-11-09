using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.PartyBalanceDetails;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Commands;
using SBGRV.Application.Features.PartyBalanceDetails.Requests.Queries;
using SBGRV.Application.Models;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.PartyBalanceDetail)]
    [ApiController]
    [Authorize]
    public class PartyBalanceDetailController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PartyBalanceDetailController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ✅ Create PartyBalanceDetail
        [HttpPost]
        [Route("create")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BaseCommandResponse>> Create([FromBody] CreatePartyBalanceDetailDto dto)
        {
            var command = new CreatePartyBalanceDetailCommand { PartyBalanceDetailDto = dto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ Update PartyBalanceDetail
        [HttpPut]
        [Route("update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseCommandResponse>> Update([FromBody] UpdatePartyBalanceDetailDto dto)
        {
            var command = new UpdatePartyBalanceDetailCommand { PartyBalanceDetailDto = dto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ Delete PartyBalanceDetail
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Route("delete/{id}")]
        public async Task<ActionResult<BaseCommandResponse>> Delete(int id)
        {
            var command = new DeletePartyBalanceDetailCommand { PartyBalanceDetailId = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ Get all PartyBalanceDetails by PartyBalanceId
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("getByPartyBalanceId/{partyBalanceId}")]
        public async Task<ActionResult<List<PartyBalanceDetailDto>>> GetByPartyBalanceId(int partyBalanceId)
        {
            var request = new GetPartyBalanceDetailsByPartyBalanceIdRequest { PartyBalanceId = partyBalanceId };
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("getByBusinessLineId/{businessLineId}")]
        public async Task<ActionResult<List<PartyBalanceDetailDto>>> GetByBusinessLineId(int businessLineId)
        {
            var request = new GetPartyBalanceDetailsByBusinessLineIdRequest { BusinessLineId = businessLineId };
            var result = await _mediator.Send(request);

            if (result == null || result.Count == 0)
            {
                return NotFound(new { Message = $"No PartyBalanceDetails found for BusinessLineId {businessLineId}." });
            }

            return Ok(result);
        }

        [HttpPost]
        [Route("createPartyBalanceWithDetails")]
        [ProducesResponseType(typeof(BaseCommandResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BaseCommandResponse>> CreateWithDetails([FromBody] CreatePartyBalanceWithDetailsRequest request)
        {
            if (request == null)
                return BadRequest(new { Message = "Invalid request data." });

            var response = await _mediator.Send(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet]
        [Route("GetCollectionByUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<PartyBalanceDetailsByUserDto>>> GetPartyBalanceByUser(
            string createdBy,
            [FromQuery] QueryParams queryParams)
        {
            var query = new GetPartyBalanceDetailsByUserWithPaginatorRequest
            {
                CreatedBy = createdBy,
                QueryParams = queryParams
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}