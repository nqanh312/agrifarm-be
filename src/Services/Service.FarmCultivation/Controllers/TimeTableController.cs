using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedApplication.Authorize.Values;
using SharedApplication.Authorize;
using SharedApplication.Pagination;
using SharedDomain.Common;
using System.ComponentModel.DataAnnotations;
using Service.FarmCultivation.Queries.Activities;
using Service.FarmCultivation.DTOs.Activities;
using Service.FarmCultivation.Commands.Activities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/time-table")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class TimeTableController : ControllerBase
    {
        private IMediator _mediator;

        public TimeTableController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            /*if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }*/

            
            
            var items = await _mediator.Send(new GetActivitiesByWeekQuery
            {
                UserId = uId,
                SiteId = sId,
            });

            return Ok(new DefaultResponse<List<ActivityResponse>>
            {
                Data = items,
                Status = 200
            });

        }



        


    }
}
