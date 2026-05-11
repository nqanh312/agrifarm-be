using EventBus.Events;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Nofitications.Commands;
using Service.Nofitications.Utils.Mail;

namespace Service.Nofitications.Controllers
{
    [Route("api/mails")]
    [ApiController]
    public class CheckMailController : ControllerBase
    {
        private IMediator _mediator;

        public CheckMailController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Check([FromForm]MailRequest request)
        {
            await _mediator.Publish(new SendMailCommand
            {
                Mail = request
            });

            return Ok();
        }

        [HttpPost("send-welcome")]
        public async Task<IActionResult> Welcome([FromForm] WelcomeEvent request)
        {
            await _mediator.Publish(new SendWelcomeEmailCommand
            {
                Mail = request
            });

            return Ok();
        }
    }
}
