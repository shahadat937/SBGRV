using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Executive;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.Features.Executives.Requests.Commands;
using SBGRV.Application.Features.Executives.Requests.Queries;
using SBGRV.Application.Features.Parties.Handlers.Queries;
using SBGRV.Application.Features.Parties.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
    [Authorize]
    [Route(SBGRVRoutePrefix.Executive)]
    [ApiController]
    
    public class ExecutiveController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ExecutiveController> _logger;

        public ExecutiveController(IMediator mediator, ILogger<ExecutiveController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }



        #region Get All Executives
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("getAll-Executives")]
        public async Task<ActionResult<PagedResult<ExecutiveDto>>> Get([FromQuery] QueryParams queryParams)
        {
            var executives = await _mediator.Send(new GetExecutiveListRequest { QueryParams = queryParams });
            return Ok(executives);
        }
        #endregion

        #region Get Executive by Id
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("get-ExecutiveById/{id}")]
        public async Task<ActionResult<ExecutiveDto>> Get(int id)
        {
            var executive = await _mediator.Send(new GetExecutiveByIdRequest { ExecutiveId = id });

            if (executive == null)
            {
                return NotFound($"Executive with ID {id} not found.");
            }

            return Ok(executive);
        }
        #endregion

        #region Create Executive
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Route("save-executive")]
        public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreateExecutiveDto executiveDto)
        {
            var command = new CreateExecutiveCommand { ExecutiveDto = executiveDto };
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        #endregion

        #region Update Executive
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("update-executive/{id}")]
        public async Task<ActionResult<BaseCommandResponse>> Put([FromBody] UpdateExecutiveDto executiveDto)
        {
            var command = new UpdateExecutiveCommand { ExecutiveDto = executiveDto };
            var response = await _mediator.Send(command);

            if (!response.Success)
            {
                return NotFound(response);
            }

            return Ok(response);
        }
        #endregion

        #region Delete Executive
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Route("delete-executive/{id}")]
        public async Task<ActionResult<BaseCommandResponse>> Delete(int id)
        {
            var command = new DeleteExecutiveCommand { ExecutiveId = id };
            var response = await _mediator.Send(command);

            if (!response.Success)
            {
                return NotFound(response);
            }

            return Ok(response);
        }
        #endregion

        #region Get Selected Executives
        [HttpGet]
        [Route("get-selectedExecutives")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(List<SelectedModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<SelectedModel>>> GetSelectedExecutives()
        {
            var executives = await _mediator.Send(new GetSelectedExecutiveListRequest());
            return Ok(executives);
        }
        #endregion


        [HttpGet("{id}/parties")]
        public async Task<ActionResult<List<PartyDto>>> GetPartiesByExecutive(int id)
        {
            var parties = await _mediator.Send(new GetPartiesByExecutiveRequest(id));
            return Ok(parties);
        }

        [HttpGet("{executiveId}/with-parties")]
        public async Task<ActionResult<ExecutiveDto>> GetExecutiveWithParties(int executiveId)
        {
            var executive = await _mediator.Send(new GetExecutiveWithPartiesRequest(executiveId));

            if (executive == null)
                return NotFound($"Executive with ID {executiveId} not found.");

            return Ok(executive);
        }

    }
}
