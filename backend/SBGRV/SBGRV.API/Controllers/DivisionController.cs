using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Division;
using SBGRV.Application.Features.Divisions.Requests.Commands;
using SBGRV.Application.Features.Divisions.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.Division)]
    [ApiController]
    [Authorize]
    public class DivisionController : ControllerBase
    {
        private readonly IMediator _mediator;      
        public DivisionController(IMediator mediator)
        {
            _mediator = mediator;
           
        }


        // ✅ Get all Divisions (Paged)
        [HttpGet]
        [Route("getAll-divisions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResult<DivisionDto>>> GetAll([FromQuery] QueryParams queryParams)
        {
            var request = new GetDivisionListRequest { QueryParams = queryParams };
            var divisions = await _mediator.Send(request);
            return Ok(divisions);
        }

        // ✅ Get All Active Divisions (Dropdown)
        [HttpGet]
        [Route("getSelected-divisions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SelectedModel>>> GetSelectedDivisions()
        {
            var divisions = await _mediator.Send(new GetSelectedDivisionRequest());
            return Ok(divisions);
        }

        // ✅ Get Division by Id
        [HttpGet]
        [Route("get-divisionById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DivisionDto>> GetById(int id)
        {
            var division = await _mediator.Send(new GetDivisionByIdRequest { Id = id });
            return Ok(division);
        }

        // ✅ Create Division
        [HttpPost]
        [Route("save-division")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Post([FromBody] CreateDivisionDto division)
        {
            var command = new CreateDivisionCommand { DivisionDto = division };
            var response = await _mediator.Send(command);
            return Ok(response);
        }


        // ✅ Update Division
        [HttpPut]
        [Route("update-division/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult> Put([FromBody] UpdateDivisionDto division)
        {
            var command = new UpdateDivisionCommand { DivisionDto = division };
            var response = await _mediator.Send(command);

            if (!response.Success)
            {
                return NotFound(new { Message = response.Message });
            }

            return Ok(response);
        }


        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        [Route("delete-division/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteDivisionCommand { Id = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }


        [HttpGet]
        [Route("getAll-divisions-with-districts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DivisionDto>>> GetAllDivisionsWithDistricts()
        {
            var result = await _mediator.Send(new GetAllDivisionsWithDistrictsRequest());
            return Ok(result);
        }

    }
}
