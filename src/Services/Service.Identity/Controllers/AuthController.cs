using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Service.Identity.Commands.Auth;
using Service.Identity.Commands.Users;
using Service.Identity.DTOs.User;
using SharedApplication.Authorize.Values;
using SharedApplication.Authorize;
using SharedDomain.Common;
using Service.Identity.DTOs.Auth;

namespace Service.Identity.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("token")]
        public async Task<IActionResult> Token([FromBody] TokenCommand command)
        {
            
            var rs = await _mediator.Send(command);
            if(rs == null || !rs.IsSuccess) return Unauthorized();
            return Ok(new DefaultResponse<AuthorizeResponse>
            {
                Data = rs,
                Status = 200
            });
        }

        [HttpPost("reset")]
        public async Task<IActionResult> ResetPass([FromBody] ResetPassRequest request)
        {

            var rs = await _mediator.Send(new SendResetEmailCommand
            {
                Email = request.Email,
                
            });

            return Accepted();

        }

        [HttpPost("reset-pass")]
        public async Task<IActionResult> ChangePasswordOnReset([FromBody] ChangePasswordOnResetRequest request)
        {

            var rs = await _mediator.Send(new ChangeAccountPasswordCommand
            {
                NewPassword = request.Password,
                UserId = request.Id

            });

            return NoContent();

        }

        [HttpPost("verify-token")]
        public async Task<IActionResult> VerifyResetToken([FromBody] VerifyTokenRequest request)
        {
            

            var rs = await _mediator.Send(new VerifyResetTokenCommand
            {
                Email = request.Email,
                Token = request.Token

            });

            return Accepted(new DefaultResponse<Guid>
            {
            });

        }
    }
}
