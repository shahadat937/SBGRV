using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.CollectionOutstandingBalance;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Commands;
using SBGRV.Application.Features.CollectionOutstandingBalances.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
    
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route(SBGRVRoutePrefix.CollectionOutstandingBalance)]
    [Authorize]
    public class CollectionOutstandingBalanceController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CollectionOutstandingBalanceController> _logger;

        public CollectionOutstandingBalanceController(IMediator mediator, ILogger<CollectionOutstandingBalanceController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("getAll-balances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<CollectionOutstandingBalanceDto>>> GetAll([FromQuery] QueryParams queryParams)
        {
            try
            {
                var balances = await _mediator.Send(new GetCollectionOutstandingBalanceListRequest { QueryParams = queryParams });
                return Ok(balances);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching collection outstanding balances");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
        // V2 endpoint
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("getAll-balances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<QueryResponse<PagedResult<CollectionOutstandingBalanceDto>>>> GetV2([FromQuery] QueryParams queryParams)
        {
            var request = new GetCollectionOutstandingBalanceListV2Request
            {
                queryParams = queryParams
            };

            var result = await _mediator.Send(request);
            return Ok(result);
        }
        [HttpGet("get-balanceById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CollectionOutstandingBalanceDto>> GetById(int id)
        {
            try
            {
                var balance = await _mediator.Send(new GetCollectionOutstandingBalanceByIdRequest { Id = id });
                if (balance == null) return NotFound($"Balance with ID {id} not found.");
                return Ok(balance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching balance by ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("create-balance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BaseCommandResponse>> Create([FromBody] CreateCollectionOutstandingBalanceDto dto)
        {
            try
            {
                var response = await _mediator.Send(new CreateCollectionOutstandingBalanceCommand { CollectionOutstandingBalanceDto = dto });
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating collection outstanding balance");
                return BadRequest(new { Message = "Error creating balance", Error = ex.Message });
            }
        }

        [HttpPut("update-balance/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseCommandResponse>> Update([FromBody] UpdateCollectionOutstandingBalanceDto dto)
        {
            try
            {
                var response = await _mediator.Send(new UpdateCollectionOutstandingBalanceCommand { CollectionOutstandingBalanceDto = dto });
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Balance not found for update. ID: {Id}", dto.Id);
                return NotFound(new { Message = $"Balance with ID {dto.Id} not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating balance with ID: {Id}", dto.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpDelete("delete-balance/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BaseCommandResponse>> Delete(int id)
        {
            try
            {
                var response = await _mediator.Send(new DeleteCollectionOutstandingBalanceCommand { Id = id });
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Balance not found for deletion. ID: {Id}", id);
                return NotFound(new { Message = $"Balance with ID {id} not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting balance with ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        //[HttpGet("get-selectedBalances")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<ActionResult<List<SelectedModel>>> GetSelectedBalances()
        //{
        //    try
        //    {
        //        var balances = await _mediator.Send(new GetSelectedCollectionOutstandingBalanceRequest());
        //        return Ok(balances);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching selected balances");
        //        return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        //    }
        //}

        
    }
}
