using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.ComfirmLatitudeLongitude;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Commands;
using SBGRV.Application.Features.ComfirmLatitudeLongitudes.Requests.Queries;
using SBGRV.Application.Models;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.ComfirmLatitudeLongitude)]
    [ApiController]
    //[Authorize]
    public class ComfirmLatitudeLongitudeController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ComfirmLatitudeLongitudeController> _logger;

        public ComfirmLatitudeLongitudeController(IMediator mediator, ILogger<ComfirmLatitudeLongitudeController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // ✅ Get all (Paged)
        [HttpGet("get-all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<ComfirmLatitudeLongitudeDto>>> GetAll([FromQuery] QueryParams queryParams)
        {
            var request = new GetComfirmLatitudeLongitudeListRequest { QueryParams = queryParams };
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        // ✅ Get by Id
        [HttpGet("get/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ComfirmLatitudeLongitudeDto>> GetById(int id)
        {
            var request = new GetComfirmLatitudeLongitudeByIdRequest { Id = id };
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        // ✅ Create
        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Create([FromBody] CreateComfirmLatitudeLongitudeDto dto)
        {
            var command = new CreateComfirmLatitudeLongitudeCommand { CreateComfirmLatitudeLongitudeDto = dto };
            var response = await _mediator.Send(command);
            _logger.LogInformation("ComfirmLatitudeLongitude created successfully with ID: {Id}", response.Id);
            return Ok(response);
        }

        // ✅ Update
        [HttpPut("update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update([FromBody] ComfirmLatitudeLongitudeDto dto)
        {
            var command = new UpdateComfirmLatitudeLongitudeCommand { ComfirmLatitudeLongitudeDto = dto };
            await _mediator.Send(command);
            _logger.LogInformation("ComfirmLatitudeLongitude updated successfully with ID: {Id}", dto.Id);
            return NoContent();
        }

        // ✅ Delete
        [HttpDelete("delete/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteComfirmLatitudeLongitudeCommand { Id = id };
            await _mediator.Send(command);
            _logger.LogInformation("ComfirmLatitudeLongitude deleted successfully with ID: {Id}", id);
            return NoContent();
        }
    }
}
