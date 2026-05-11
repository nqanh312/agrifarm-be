using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Media.Utils;
using SharedDomain.Common;
using Newtonsoft.Json;
using MediatR;
using Service.Media;
using Service.Media.Queries;
using Service.Media.Commands;
using System.ComponentModel.DataAnnotations;

namespace Services.Media.Controllers
{
    [Route("api/v{version:apiVersion}/files")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private IMediator _mediator;

        public FilesController(IMediator mediator)
        {

            
            _mediator = mediator;
        }

        /*[AllowAnonymous]
        [HttpPost("check")]
        public async Task<IActionResult> Check()
        {
            var z = configuration.GetAWSOptions();
            //z.Credentials = new BasicAWSCredentials("", "");
            //var x = JsonConvert.SerializeObject(z.Credentials);

            return Ok(new DefaultResponse<string>
            {
                Data = x,
                Status = 200
            });
        }*/

        //[AllowAnonymous]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file, [FromQuery]string? prefix = "drafts")
        {
            var rs =  await _mediator.Send(new UploadFileCommand { 
                Prefix = prefix,
                File = file
            });
            
            return Ok(new DefaultResponse<string>
            {
                Data = rs,
                Status = 201
            });
        }

        [HttpPost("upload-batch")]
        public async Task<IActionResult> UploadFilesBatch(
            [MaxLength(3)][Required]IFormFile[] files, [FromQuery] string? prefix = "drafts")
        {
            var rs = await _mediator.Send(new UploadFilesBatchCommand
            {
                Prefix = prefix,
                Files = files
            });

            return Ok(new DefaultResponse<List<string>>
            {
                Data = rs,
                Status = 201
            });
        }



        [AllowAnonymous]
        [HttpGet("get")]
        public async Task<IActionResult> GetFileByKeyAsync(string path)
        {
            var rs = await _mediator.Send(new GetFileQuery
            {
                Path = path
            });
            if(rs == null)
            {
                return NotFound();
            }
            return File(rs.ResponseStream, rs.Headers.ContentType);
        }

        [AllowAnonymous]
        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            
            
            return Ok();
        }
    }


}
