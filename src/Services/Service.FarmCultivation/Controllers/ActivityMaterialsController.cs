using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.FarmCultivation.Commands.Activities.Locations;
using Service.FarmCultivation.Commands.Activities.Materials;
using Service.FarmCultivation.DTOs.Activities.Locations;
using Service.FarmCultivation.DTOs.Activities.Materials;
using SharedApplication.Authorize;
using SharedDomain.Common;
using System.ComponentModel.DataAnnotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/act-materials")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class ActivityMaterialsController : ControllerBase
    {
        private IMediator _mediator;

        public ActivityMaterialsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok();
        }

        

        
        [HttpPost("add")]
        public async Task<IActionResult> Set([FromQuery][Required]Guid activityId, [FromBody]MaterialRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new AddMaterialCommand
            {
                ActivityId = activityId,
                Material = request,
                SiteId = sId,
                UserId = uId
                
            });

            return Accepted(new DefaultResponse<Guid>
            {
                Data = rs,
                Status = 202
            });
        }

        
        [HttpDelete("remove")]
        public async Task<IActionResult> Remove([FromQuery][Required] Guid activityId, [FromQuery][Required] Guid locationId)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            var rs = await _mediator.Send(new RemoveMaterialCommand
            {
                ActivityId = activityId,
                MaterialId = locationId,
                SiteId = sId,
                UserId = uId
            });

            return Accepted(new DefaultResponse<string>
            {

            });
        }
    }
}
