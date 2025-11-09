using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.PartyBalanceRecovery;
using SBGRV.Application.DTOS.RecoveryCollection;
using SBGRV.Application.Features.PartyBalanceRecoveries.Requests.Queries;
using SBGRV.Application.Features.RecoveryCollections.Requests.Commands;
using SBGRV.Application.Features.RecoveryCollections.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
  
    [Route(SBGRVRoutePrefix.PartyBalanceRecovery)]
    [ApiController]
    [Authorize]
    public class PartyBalanceRecoveryController : ControllerBase
    { 

        private readonly IMediator _mediator;

        public PartyBalanceRecoveryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ✅ GET: All PartyBalanceRecovery
        [HttpGet]
        [Route("getAll-party-balance-recovery")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResult<PartyBalanceRecoveryDto>>> Get([FromQuery] QueryParams queryParams)
        {
            var result = await _mediator.Send(new GetPartyBalanceRecoveryListRequest { QueryParams = queryParams });
            return Ok(result);
        }

        // ✅ GET: PartyBalanceRecovery by Id
        [HttpGet]
        [Route("get-party-balance-recoveryById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PartyBalanceRecoveryDto>> Get(int id)
        {
            var result = await _mediator.Send(new GetPartyBalanceRecoveryCollectionByIdRequest { CollectionId = id });

            if (result == null)
                return NotFound($"PartyBalanceRecovery with ID {id} not found.");

            return Ok(result);
        }

        // ✅ POST: Create PartyBalanceRecovery
        [HttpPost]
        [Route("create-party-balance-recovery")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreatePartyBalanceRecoveryDto collectionDto)
        {
            var command = new CreatePartyBalanceRecoveryCommand { RecoveryCollectionDto = collectionDto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ PUT: Update PartyBalanceRecovery
        [HttpPut]
        [Route("update-party-balance-recovery/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BaseCommandResponse>> Put([FromBody] UpdatePartyBalanceRecoveryDto collectionDto)
        {
            var command = new UpdatePartyBalanceRecoveryCommand { RecoveryCollectionDto = collectionDto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ DELETE: PartyBalanceRecovery
        [HttpDelete]
        [Route("delete-party-balance-recovery/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BaseCommandResponse>> Delete(int id)
        {
            var command = new DeletePartyBalanceRecoveryCommand { CollectionId = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // ✅ GET: Selected PartyBalanceRecovery
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("get-selected-party-balance-recovery")]
        public async Task<ActionResult<List<SelectedModel>>> GetSelected()
        {
            var result = await _mediator.Send(new GetSelectedPartyBalanceRecoveryListRequest());
            return Ok(result);
        }



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("get-party-balance-recovery/{balanceId}")]
        public async Task<ActionResult<List<PartyBalanceRecoveryDto>>> GetByBalanceId(int balanceId)
        {
            var collections = await _mediator.Send(new GetPartyBalanceRecoveryByBalanceIdRequest
            {
                CollectionBalanceId = balanceId
            });

            return Ok(collections);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("UserTrackingRecord")]
        public async Task<ActionResult<List<PartyBalanceRecoveryByUserDto>>> GetPartyBalanceRecoveryByUser(
            [FromQuery] string createdBy,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            if (!Guid.TryParse(createdBy, out Guid createdByGuid))
                return BadRequest("Invalid GUID format for 'createdBy'.");

            var request = new GetPartyBalanceRecoveryByUserRequest
            {
                CreatedBy = createdByGuid,
                StartDate = startDate,
                EndDate = endDate
            };

            var result = await _mediator.Send(request);

            if (result == null || result.Count == 0)
                return NotFound("No recovery data found for the specified user and date range.");

            return Ok(result);
        }




    }
}

