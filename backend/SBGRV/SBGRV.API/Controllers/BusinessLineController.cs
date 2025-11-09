using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.BloodGroup;
using SBGRV.Application.DTOS.BusinessLine;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Features.BloodGroups.Requests.Commands;
using SBGRV.Application.Features.BloodGroups.Requests.Queries;
using SBGRV.Application.Features.BusinessLines.Requests.Commands;
using SBGRV.Application.Features.BusinessLines.Requests.Queries;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    //[Route($"{SBGRVRoutePrefix.BusinessLine}/v{{version:apiVersion}}")]
    [Route(SBGRVRoutePrefix.BusinessLine)]
    [Authorize]
    public class BusinessLineController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BusinessLineController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("getAll-BusinessLine")]
        public async Task<ActionResult<List<BusinessLineDto>>> Get([FromQuery] QueryParams queryParams)
        {
            if (queryParams == null)
                queryParams = new QueryParams { PageNumber = 1, PageSize = 10 };

            var businessLines = await _mediator.Send(new GetBusinessLineListRequest { QueryParams = queryParams });
            return Ok(businessLines);
        }

        [HttpGet, MapToApiVersion("2.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Route("getAll-BusinessLine")]
        public async Task<IActionResult> GetV2([FromQuery] QueryParams queryParams)
        {
              queryParams ??= new QueryParams(); // default if null

            var request = new GetBusinessLineListV2Request { queryParams = queryParams };

            var businessLines = await _mediator.Send(request);

            return Ok(businessLines);
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Route("get-BusinessLineById/{id}")]
        public async Task<ActionResult<BusinessLineDto>> Get(int id)
        {
            var businessLine = await _mediator.Send(new GetBusinessLineByIdRequest { BusinesslineId = id });

            if (businessLine == null)
            {
                return NotFound($"BusinessLine with ID {id} not found.");
            }

            return Ok(businessLine);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [Route("save-businessLine")]
        public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreateBusinessLineDto businessLine)
        {
            var command = new CreateBusinessLineCommand { BusinessLineDto = businessLine };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesDefaultResponseType]
        [Route("update-businessLine/{id}")]
        public async Task<ActionResult> Put([FromBody] BusinessLineDto BusinessLine)
        {
            var command = new UpdateBusinessLineCommand { BusinessLineDto = BusinessLine };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        [Route("delete-businessLine/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteBusinessLineCommand { BusinesslineId = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpGet]
        [Route("get-selectedBusinessLines")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SelectedModel>>> GetSelectedBusinessLines()
        {
            var businessLines = await _mediator.Send(new GetSelectedBusinessLineListRequest { });
            return Ok(businessLines);
        }


    }
}
