using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Service.FarmCultivation.Commands.Activities;
using Service.FarmCultivation.Commands.Activities.Participants;
using Service.FarmCultivation.DTOs.Activities;
using Service.FarmCultivation.DTOs.Activities.Participants;
using Service.FarmCultivation.Queries.Activities;
using SharedApplication.Authorize;
using SharedApplication.Authorize.Values;
using SharedApplication.Pagination;
using SharedDomain.Common;
using SharedDomain.Defaults;
using System.ComponentModel.DataAnnotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmScheduling.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class ActivitiesController : ControllerBase
    {
        private IMediator _mediator;

        public ActivitiesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(
            [FromQuery][Required] Guid id,
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);


            var item = await _mediator.Send(new GetActivityByIdQuery
            {
                Id = id,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                UserId = uId,
                IsPassout = User.IsInRole(Roles.Manager)||User.IsInRole(Roles.Admin)
            });

            return Ok(new DefaultResponse<ActivityResponse>
            {
                Data = item,
                Status = 200
            });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            PaginationRequest page = new(pageNumber, pageSize);
            var items = await _mediator.Send(new GetSumActivitiesQuery
            {
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                Pagination = page
            });

            Response.AddPaginationHeader(items.MetaData);
            return Ok(new DefaultResponse<List<ActivityResponse>>
            {
                Data = items,
                Status = 200
            });
        }

        [HttpGet("by-month")]
        public async Task<IActionResult> GetByMonth(
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] Guid? siteId = null)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            var items = await _mediator.Send(new GetActivitiesByMonthQuery
            {
                Month = month??DateTime.Today.Month,
                Year = year?? DateTime.Today.Year,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
            });

            return Ok(new DefaultResponse<List<ActivityByMonthResponse>>
            {
                Data = items,
                Status = 200
            });
        }

        [HttpGet("by-date")]
        public async Task<IActionResult> GetByDate(
            [FromQuery] DateTime? date = null,
            [FromQuery] Guid? siteId = null)
        {
            
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            var items = await _mediator.Send(new GetActivitiesByDateQuery
            {
                Date = date??DateTime.Today,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
            });

            return Ok(new DefaultResponse<List<ActivityResponse>>
            {
                Data = items,
                Status = 200
            });
        }


        [Authorize(Roles = Roles.Admin+", "+Roles.Manager)]
        [HttpPost("post")]
        public async Task<IActionResult> Post(
            [FromBody] ActivityCreateRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new CreateActivityCommand
            {
                Activity = request,
                SiteId = sId,
                AssignerId = uId
                
            });

            return StatusCode(201, new DefaultResponse<ActivityResponse>
            {
                Data = rs,
                Status = 201
            });
        }


        [Authorize(Roles = Roles.Admin + ", " + Roles.Manager)]
        [HttpPut("put")]
        public async Task<IActionResult> Put(
            [Required][FromQuery]Guid id, 
            [FromBody] ActivityInfoRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new UpdateActivityCommand
            {
                Activity = request,
                Id = id,

            });

            return NoContent();
        }

        [HttpPost("done")]
        public async Task<IActionResult> Done([FromQuery][Required] Guid activityId)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor) return StatusCode(404);

            var rs = await _mediator.Send(new MarkDoneCommand
            {
                Id = activityId,
                UserId = uId
            });

            return NoContent();
        }

        [HttpPut("invitation")]
        public async Task<IActionResult> CheckInvitation(
            [Required][FromQuery] Guid id,
            [Required][FromQuery] bool accept)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new DecideActivityInvitingCommand
            {
                Accept = accept,
                SenderId = uId,
                Id = id,

            });

            return Accepted();
        }


        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([Required][FromQuery]Guid id)
        {
            await _mediator.Send(new DeleteActivityCommand
            {
                Id = id
            });
            return NoContent();
        }
    }
}
