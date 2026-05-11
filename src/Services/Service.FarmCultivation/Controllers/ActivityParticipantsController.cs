using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.FarmCultivation.Commands.Activities.Locations;
using Service.FarmCultivation.Commands.Activities.Participants;
using Service.FarmCultivation.DTOs.Activities.Participants;
using SharedApplication.Authorize;
using SharedDomain.Common;
using SharedDomain.Defaults;
using System;
using System.ComponentModel.DataAnnotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/act-participants")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class ActivityParticipantsController : ControllerBase
    {
        private IMediator _mediator;

        public ActivityParticipantsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok();
        }

        

        
        [HttpPost("add")]
        public async Task<IActionResult> Set([FromQuery][Required]Guid activityId, [FromBody]ParticipantRequest request)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (request.Id == uId)
            {
                return StatusCode(400);
            }
            var rs = await _mediator.Send(new AddActivityParticipantCommand
            {
                ActivityId = activityId,
                Participant = request,
                AcceptState = DecisonOption.Waiting,
                SenderId = uId
                
            });

            return Accepted(new DefaultResponse<Guid>
            {
                Data = rs,
                Status = 202
            });
        }

        
        [HttpDelete("remove")]
        public async Task<IActionResult> Remove(
            [FromQuery][Required] Guid activityId, 
            [FromQuery][Required] Guid userId,
            [FromQuery]int role)
        {
            if(role== (int)ActivityRole.Assigner || !Enum.IsDefined(typeof(ActivityRole), role))
            {
                return StatusCode(400);
            }
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if(userId == uId)
            {
                return StatusCode(400);
            }
            var rs = await _mediator.Send(new RemoveParticipantCommand
            {
                ActivityId = activityId,
                ParticipantId = userId,
                SiteId = sId,
                UserId = uId,
                Role =(ActivityRole)role
            });

            return Accepted(new DefaultResponse<Guid>
            {
                Data = rs,
                Status = 202
            });
        }
    }
}
