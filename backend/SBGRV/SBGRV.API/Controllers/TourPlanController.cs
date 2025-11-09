using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBGRV.Application;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.Party;
using SBGRV.Application.DTOS.TourInfo;
using SBGRV.Application.Features.TourInfos.Requests.Commands;
using SBGRV.Application.Features.TourInfos.Requests.Queries;
using SBGRV.Application.Models;
using SBGRV.Shared.Models;

namespace SBGRV.API.Controllers
{
    [Route(SBGRVRoutePrefix.TourPlan)]
    [ApiController]
    [Authorize]
    public class TourPlanController : ControllerBase
    {
        private readonly IMediator _mediator;
 
        public TourPlanController(IMediator mediator)
        {
            _mediator = mediator;
        
        }


        [HttpGet]
        [Route("getAll-TourPlans")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<TourPlanDto>>> Get([FromQuery] QueryParams queryParams)
        {
            var tourPlans = await _mediator.Send(new GetTourPlanListRequest { QueryParams = queryParams });
            return Ok(tourPlans);
        }

        [HttpGet]
        [Route("get-TourPlanById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TourPlanDto>> Get(int id)
        {
            var tourPlan = await _mediator.Send(new GetTourPlanByIdRequest { TourId = id });

            if (tourPlan == null)
                return NotFound($"TourPlan with ID {id} not found.");

            return Ok(tourPlan);
        }

        [HttpPost]
        [Route("save-tourPlan")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreateTourPlanDto tourPlan)
        {
            var command = new CreateTourPlanCommand { TourPlanDto = tourPlan };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPut]
        [Route("update-tourPlan/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Put([FromBody] UpdateTourPlanDto tourPlan)
        {
            var command = new UpdateTourPlanCommand { TourPlanDto = tourPlan };
            var response = await _mediator.Send(command);

            if (!response.Success)
                return NotFound(new { Message = $"TourPlan with ID {tourPlan.TourId} not found." });

            return Ok(response);
        }



        [HttpDelete]
        [Route("delete-tourPlan/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteTourPlanCommand { TourPlanDto = new DeleteTourPlanDto { TourId = id } };
            var response = await _mediator.Send(command);

            if (!response.Success)
                return NotFound(new { Message = $"TourPlan with ID {id} not found." });

            return Ok(response);
        }

        [HttpGet]
        [Route("get-selectedTourPlans")]
        public async Task<ActionResult<List<SelectedModel>>> GetSelectedTourPlans()
        {
            var tourPlans = await _mediator.Send(new GetSelectedTourPlanListRequest());
            return Ok(tourPlans);
        }

        

        [HttpGet()]
        [Route("MyAssignedTour")]
        public async Task<ActionResult<List<MyAssignedPartyDto>>> GetAssignedParties([FromQuery] string assignedUserId)
        {
            var result = await _mediator.Send(new GetTourInfoByUserRequest { AssignedUserId = assignedUserId });
            return Ok(result);
        }

        [HttpGet("tour-info-by-user-with-paginator")]
        public async Task<ActionResult<PagedResult<MyAssignedPartyDto>>> GetTourInfoByUser(
            string loginUserId, [FromQuery] QueryParams queryParams)
        {
            var query = new GetTourInfoByUserWithPaginatorRequest
            {
                LoginUserId = loginUserId,
                QueryParams = queryParams
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

       

        [HttpGet()]
        [Route("latest-pending-tour-date")]
        public async Task<ActionResult<PendingTourDateDto>> GetLatestPendingTourDate([FromQuery] string assignedUser, [FromQuery] int partyBalanceDetailId)
        {
            var request = new GetPendingTourDatesRequest
            {
                AssignedUser = assignedUser,
                PartyBalanceDetailId = partyBalanceDetailId
            };

            var result = await _mediator.Send(request);

            if (result == null)
                return NotFound();

            return Ok(result);
        }




    }
}
