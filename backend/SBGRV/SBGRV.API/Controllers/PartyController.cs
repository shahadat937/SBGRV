using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Features.Parties.Requests.Commands;
using SBGRV.Application.Features.Parties.Requests.Queries;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.Party)]
    [ApiController]
    [Authorize]
    public class PartyController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PartyController(IMediator mediator)
        {
            _mediator = mediator;
        
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("getAll-Parties")]
        public async Task<ActionResult<List<PartyDto>>> Get([FromQuery] QueryParams queryParams)
        {
            var parties = await _mediator.Send(new GetPartyListRequest { QueryParams = queryParams });
            return Ok(parties);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("get-PartyById/{id}")]
        public async Task<ActionResult<PartyDto>> Get(int id)
        {
            var party = await _mediator.Send(new GetPartyByIdRequest { Id = id });

            if (party == null)
            {
                return NotFound($"Party with ID {id} not found.");
            }

            return Ok(party);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Route("save-party")]
        public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreatePartyDto party)
        {
            var command = new CreatePartyCommand { PartyDto = party };
            var response = await _mediator.Send(command);
            return Ok(response);
        }


        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        [Route("update-party/{id}")]
        public async Task<ActionResult> Put([FromBody] UpdatePartyDto party)
        {
            var command = new UpdatePartyCommand { PartyDto = party };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        [Route("delete-party/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeletePartyCommand { PartyId = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("get-selectedParties")]
        public async Task<ActionResult<List<SelectedModel>>> GetSelectedParties()
        {
            var parties = await _mediator.Send(new GetSelectedPartyListRequest());
            return Ok(parties);
        }

        [HttpGet]
        [Route("getAll-partiesByDistrict/{districtId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<List<PartyDto>>> GetAllByDistrictId(int districtId)
        {
            var request = new GetAllPartyByDistrictIdRequest { DistrictId = districtId };
            var parties = await _mediator.Send(request);

            if (parties == null || parties.Count == 0)
            {
                return NotFound(new { Message = $"No parties found for DistrictId {districtId}." });
            }

            return Ok(parties);
        }

        [HttpGet]
        [Route("getAll-partiesByDivisionId/{divisionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<List<PartyDto>>> GetAllPartiesByDivisionId(int divisionId)
        {
            var request = new GetAllPartyByDivisionIdRequest { DivisionId = divisionId };
            var parties = await _mediator.Send(request);

            if (parties == null || !parties.Any())
            {
                return NotFound(new { Message = $"No parties found for DivisionId {divisionId}." });
            }

            return Ok(parties);
        }

        [HttpGet]
        [Route("getAll-partiesByThanaId/{thanaId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<List<PartyDto>>> GetAllPartiesByThanaId(int thanaId)
        {
            var request = new GetAllPartyByThanaIdRequest { ThanaId = thanaId };
            var parties = await _mediator.Send(request);

            if (parties == null || !parties.Any())
            {
                return NotFound(new { Message = $"No parties found for ThanaId {thanaId}." });
            }

            return Ok(parties);
        }

        [HttpGet]
        [Route("getAll-partiesByExecutiveId/{executiveId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<List<PartyDto>>> GetAllPartiesByExecutiveId(int executiveId)
        {
            var request = new GetAllPartyByExecutiveIdRequest { ExecutiveId = executiveId };
            var parties = await _mediator.Send(request);

            if (parties == null || !parties.Any())
            {
                return NotFound(new { Message = $"No parties found for ExecutiveId {executiveId}." });
            }

            return Ok(parties);
        }
    }
}
