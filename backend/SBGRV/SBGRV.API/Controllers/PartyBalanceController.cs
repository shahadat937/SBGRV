using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.PartyBalance;
using SBGRV.Application.Features.PartyBalances.Requests.Commands;
using SBGRV.Application.Features.PartyBalances.Requests.Queries;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.PartyBalance)]
    [ApiController]
    [Authorize]
    public class PartyBalanceController : ControllerBase
    {

        private readonly IMediator _mediator;

        public PartyBalanceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ✅ Get All PartyBalances
        [HttpGet]
        [Route("getAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<PartyBalanceDto>>> GetAll()
        {
            var request = new GetAllPartyBalancesRequest {  };
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        // ✅ Get PartyBalance by Id
        [HttpGet]
        [Route("getById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PartyBalanceDto>> GetById(int id)
        {
            var request = new GetPartyBalanceByIdRequest { PartyBalanceId = id };
            var result = await _mediator.Send(request);

            if (result == null)
                return NotFound(new { Message = $"PartyBalance with Id {id} not found." });

            return Ok(result);
        }

        // ✅ Create PartyBalance
        [HttpPost]
        [Route("create")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseCommandResponse>> Create([FromBody] CreatePartyBalanceDto dto)
        {
            var command = new CreatePartyBalanceCommand { PartyBalanceDto = dto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ Update PartyBalance
        [HttpPut]
        [Route("update/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseCommandResponse>> Update([FromBody] UpdatePartyBalanceDto dto)
        {
            var command = new UpdatePartyBalanceCommand { PartyBalanceDto = dto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ Delete PartyBalance
        [HttpDelete]
        [Route("delete/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseCommandResponse>> Delete(int id)
        {
            var command = new DeletePartyBalanceCommand { PartyBalanceId = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ Get All PartyBalances by PartyId
        [HttpGet]
        [Route("getAllByPartyId/{partyId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<PartyBalanceDto>>> GetAllByPartyId(int partyId)
        {
            var request = new GetAllPartyBalancesByPartyIdRequest { PartyId = partyId };
            var result = await _mediator.Send(request);

            if (result == null || !result.Any())
                return NotFound(new { Message = $"No PartyBalances found for PartyId {partyId}." });

            return Ok(result);
        }


        [HttpGet]
        [Route("getByAssignedUser/{assignedUser}")]
        [ProducesResponseType(typeof(List<CollectionByUserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<CollectionByUserDto>>> GetByAssignedUser(string assignedUser)
        {
            var request = new GetPartyBalanceByUserRequest { AssignedUser = assignedUser };
            var result = await _mediator.Send(request);

            if (result == null || result.Count == 0)
            {
                return NotFound(new { Message = $"No party balances found for user {assignedUser}" });
            }

            return Ok(result);
        }

    }
}

