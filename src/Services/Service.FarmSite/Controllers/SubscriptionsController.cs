using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.FarmSite.DTOs.Farms;
using Service.FarmSite.Queries.Farms;
using SharedApplication.Authorize.Values;
using SharedApplication.Authorize;
using SharedApplication.Pagination;
using SharedDomain.Common;
using Service.FarmSite.Queries.Subscriptions;
using Service.FarmSite.DTOs.Subscriptions;
using Service.FarmSite.Commands.Farms;
using SharedDomain.Defaults;
using Service.FarmSite.Commands;

namespace Service.FarmSite.Controllers
{
    [Authorize]
    [Route("api/v{version:apiVersion}/subcriptions")]
    [ApiVersion("1.0")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private IMediator _mediator;

        public SubscriptionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null)
        {

            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);


            if (identity != SystemIdentity.Supervisor && siteId == null)
            {
                return NotFound();
            }

            PaginationRequest page = new(pageNumber, pageSize);
            var items = await _mediator.Send(new GetFarmSubscriptionsQuery
            {
                Pagination = page,
                SiteId = identity != SystemIdentity.Supervisor ? siteId.Value : sId
            });


            return Ok(new DefaultResponse<List<SubscriptionResponse>>
            {
                Data = items,
                Status = 200
            });


            
        }

        [HttpGet("current")]
        public async Task<IActionResult> Current(
            [FromQuery] Guid? siteId = null)
        {

            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);


            if (identity != SystemIdentity.Supervisor && siteId == null)
            {
                return NotFound();
            }

            var items = await _mediator.Send(new GetCurrentSubscriptionQuery
            {
                    
                SiteId = identity != SystemIdentity.Supervisor?siteId.Value:sId,
                    
            });


            return Ok(new DefaultResponse<SubscriptionResponse>
            {
                Data = items,
                Status = 200
            });
        }


        [Authorize(Roles = Roles.Admin)]
        [HttpPost("renew")]
        public async Task<IActionResult> Renew([FromBody] SubscriptionRenewRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new CreateSubscriptBillCommand
            {
                SiteId = sId,
                EndIn = request.EndIn,
                Price = request.Price,
                SolutionId = request.SolutionId,
                StartIn = request.StartIn
            });

            return Accepted(new DefaultResponse<bool>
            {
                Data = true,
                Status = 202
            });
        }

    }
}
