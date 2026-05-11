using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Nofitications.Commands;
using Service.Nofitications.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Services.Nofitications.Controllers
{
    [Route("api/hubs")]
    [ApiController]
    public class CheckHubController : ControllerBase
    {

        private IMediator _mediator;

        public CheckHubController(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        //[Authorize]
        [HttpGet("check")]
        public async Task<IActionResult> Check()
        {
            //await _notifyHub.Clients.All.NotiMessage("nam", "welcome");
            //await _notifyHub.Clients.All.TestHere("nam");
            //await _commonHub.Clients.All.SendAsync("messageReceived", "data ne 01");
            await _mediator.Publish(new MakeNotifyCommand
            {
                CreatedDate = DateTime.Now,
                Message = "test from site",
                Target = "e81dc1f2-4956-4630-b070-9e270713e0a1",
                Type = EventBus.Defaults.NotifyType.Common


            });
            await _mediator.Publish(new MakeNotifyCommand
            {
                CreatedDate = DateTime.Now,
                Message = "test from user",
                Target = "2cc8643c-7af7-4750-9870-73c0182d3ae4",
                Type = EventBus.Defaults.NotifyType.Common


            });
            return Ok("has sent");
        }

        
        [HttpPost("warning-disease")]
        public async Task<IActionResult> WarningDisease([FromBody] WarningDiseaseRequest request)
        {
            await _mediator.Publish(new WarningDiseaseCommand
            {
                CreatedDate = DateTime.Now,
                Message = $"Cảnh báo: Bệnh {request.DiseaseName} cách bạn {request.Distance}",
                Target = request.SiteId.ToString()!,
                Type = EventBus.Defaults.NotifyType.Disease
            });

            return Ok("sent succesfully!");
        }



    }
}
