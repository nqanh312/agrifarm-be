using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.FarmCultivation.Commands.Activities.Additions;
using Service.FarmCultivation.DTOs.Additions;
using Service.FarmCultivation.DTOs.Details;
using Service.FarmCultivation.Queries.Activities;
using Service.FarmCultivation.Queries.Activities.Actions;
using SharedApplication.Authorize;
using SharedDomain.Common;
using SharedDomain.Defaults;
using System.ComponentModel.DataAnnotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/additions")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class AdditionActionsController : ControllerBase
    {
        private IMediator _mediator;

        public AdditionActionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("treatment-detail")]
        public async Task<IActionResult> GetTreatment([Required][FromQuery] Guid activityId)
        {

            var rs = await _mediator.Send(new GetTreatmentDetailQuery
            {
                ActivityId = activityId
            });

            return Ok(new DefaultResponse<TreatmentDetailResponse>
            {
                Data = rs,
                Status = 200
            });
        }

        [HttpGet("training-detail")]
        public async Task<IActionResult> GetTraining([Required][FromQuery] Guid activityId)
        {

            var rs = await _mediator.Send(new GetTrainingDetailQuery
            {
                ActivityId = activityId
            });

            return Ok(new DefaultResponse<TrainingDetailResponse>
            {
                Data = rs,
                Status = 200
            });
        }

        [HttpGet("harvest-detail")]
        public async Task<IActionResult> GetHarvest([Required][FromQuery] Guid activityId)
        {

            var rs = await _mediator.Send(new GetHarvestDetailQuery
            {
                ActivityId = activityId
            });

            return Ok(new DefaultResponse<HarvestDetailResponse>
            {
                Data = rs,
                Status = 200
            });
        }


        [Authorize(Roles = Roles.Admin+","+Roles.Manager)]
        [HttpPost("create-harvest")]
        public async Task<IActionResult> CreateHarvest([Required][FromQuery] Guid activityId, 
            [FromBody]HarvestActionCreateRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new CreateHarvestAdditionCommand
            {
                ActivityId = activityId,
                LocationId = request.LandId,
                SiteId = sId,
                UserId = uId
            });

            return Accepted(new DefaultResponse<Guid>
            {
                Data = rs,
                Status = 202
            });
        }


        [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
        [HttpPost("create-training")]
        public async Task<IActionResult> CreateTraining([Required][FromQuery] Guid activityId,
            [FromBody] TrainingActionCreateRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new CreateTrainingAdditionCommand
            {
                ActivityId = activityId,
                Detail = request,
                UserId = uId,
                SiteId = sId
            });

            return Accepted(new DefaultResponse<Guid>
            {
                Data = rs,
                Status = 202
            });
        }


        [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
        [HttpPost("create-assessment")]
        public async Task<IActionResult> CreateAssessment([Required][FromQuery] Guid activityId,
            [FromBody] AssessmentActionCreateRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new CreateAssessmentAdditionCommand
            {
                ActivityId = activityId,
                Detail = request,
                UserId = uId,
                SiteId = sId
            });

            return Accepted(new DefaultResponse<Guid>
            {
                Data = rs,
                Status = 202
            });
        }



        [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
        [HttpPost("create-treatment")]
        public async Task<IActionResult> CreateTreatment([Required][FromQuery] Guid activityId,
            [FromBody] TreatmentActionCreateRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new CreateTreatmentAdditionCommand
            {
                ActivityId = activityId,
                Detail = request,
                UserId = uId,
                SiteId = sId
            });

            return Accepted(new DefaultResponse<Guid>
            {
                Data = rs,
                Status = 202
            });
        }


        [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
        [HttpDelete("remove")]
        public async Task<IActionResult> Remove([Required][FromQuery] Guid activityId)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new RemoveActivityAdditionCommand
            {
                ActivityId = activityId,
                UserId = uId,
                SiteId = sId
            });

            return NoContent();
        }


    }
}
