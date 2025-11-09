using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Thana;
using SBGRV.Application.Features.Thanas.Requests.Commands;
using SBGRV.Application.Features.Thanas.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Shared.Models;

[Route(SBGRVRoutePrefix.Thana)]
[ApiController]
[Authorize]
public class ThanaController : ControllerBase
{
    private readonly IMediator _mediator;

    public ThanaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ✅ Get all Thanas (Paged)
    [HttpGet]
    [Route("getAll-thanas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ThanaDto>>> GetAll([FromQuery] QueryParams queryParams)
    {
        var request = new GetThanaListRequest { QueryParams = queryParams };
        var thanas = await _mediator.Send(request);
        return Ok(thanas);
    }

    // ✅ Get all Active Thanas (Dropdown)
    [HttpGet]
    [Route("getSelected-thanas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SelectedModel>>> GetSelectedThanas()
    {
        var thanas = await _mediator.Send(new GetSelectedThanaListRequest());
        return Ok(thanas);
    }

    // ✅ Get Thana by Id
    [HttpGet]
    [Route("get-thanaById/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ThanaDto>> GetById(int id)
    {
        var thana = await _mediator.Send(new GetThanaByIdRequest { Id = id });
        return Ok(thana);
    }

    // ✅ Create Thana
    [HttpPost]
    [Route("save-thana")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Post([FromBody] CreateThanaDto thanaDto)
    {
        var command = new CreateThanaCommand { ThanaDto = thanaDto };
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    // ✅ Update Thana
    [HttpPut]
    [Route("update-thana/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult> Put([FromBody] UpdateThanaDto thanaDto)
    {
        var command = new UpdateThanaCommand { ThanaDto = thanaDto };
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    // ✅ Delete Thana
    [HttpDelete]
    [Route("delete-thana/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult> Delete(int id)
    {
        var command = new DeleteThanaCommand { Id = id };
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    // ✅ Get Thanas by DistrictId
    [HttpGet]
    [Route("getAll-thanasByDistrictId/{districtId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<List<ThanaDto>>> GetAllByDistrictId(int districtId)
    {
        var request = new GetAllThanaByDistrictIdRequest { DistrictId = districtId };
        var thanaList = await _mediator.Send(request);
        return Ok(thanaList);
    }
}