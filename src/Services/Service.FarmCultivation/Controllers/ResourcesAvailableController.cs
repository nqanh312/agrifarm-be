using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.FarmCultivation.DTOs;
using Service.FarmCultivation.DTOs.Activities.Participants;
using Service.FarmCultivation.Queries.Activities.Sub;
using SharedApplication.Authorize;
using SharedApplication.Authorize.Values;
using SharedApplication.Pagination;
using SharedDomain.Common;
using SharedDomain.Defaults;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/act-resource")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class ResourcesAvailableController : ControllerBase
    {
        private IMediator _mediator;

        public ResourcesAvailableController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("locations")]
        public async Task<IActionResult> Locations(
            [FromQuery] string key = "",
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null
        )
        {


            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            PaginationRequest page = new(pageNumber, pageSize);
            var rs = await _mediator.Send(new FindLocationsQuery
            {
                Key = key,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                Pagination = page
                
            });
            Response.AddPaginationHeader(rs.MetaData);
            return Ok(new DefaultResponse<List<LandVM>>
            {
                Data = rs,
                Status = 200

            });
        }

        [HttpGet("materials")]
        public async Task<IActionResult> Materials(
            [FromQuery] string key = "",
            [FromQuery] string? cate = "",
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null
        )
        {


            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            PaginationRequest page = new(pageNumber, pageSize);
            var rs = await _mediator.Send(new FindMaterialsQuery
            {
                Cate = cate,
                Key = key,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                Pagination = page

            });
            Response.AddPaginationHeader(rs.MetaData);
            return Ok(new DefaultResponse<List<ComponentResponse>>
            {
                Data = rs,
                Status = 200

            });
        }

        [HttpGet("participants")]
        public async Task<IActionResult> participants(
            [FromQuery] string key = "",
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null
        )
        {


            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            PaginationRequest page = new(pageNumber, pageSize);
            var rs = await _mediator.Send(new FindParticipantsQuery
            {
                Key = key,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                Pagination = page

            });
            Response.AddPaginationHeader(rs.MetaData);
            return Ok(new DefaultResponse<List<ParticipantResponse>>
            {
                Data = rs,
                Status = 200

            });
        }
    }
}
