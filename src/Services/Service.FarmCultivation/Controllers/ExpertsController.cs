using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.FarmCultivation.Commands.Experts;
using Service.FarmCultivation.DTOs.Experts;
using Service.FarmCultivation.Queries.Experts;
using SharedApplication.Authorize;
using SharedApplication.Authorize.Values;
using SharedApplication.Pagination;
using SharedDomain.Common;
using SharedDomain.Entities.Training;
using System.ComponentModel.DataAnnotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class ExpertsController : ControllerBase
    {
        private IMediator _mediator;

        public ExpertsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(
            [FromQuery] string? key = "",
            [FromQuery] Guid? id = null,
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            if (id == null)
            {
                if (identity == SystemIdentity.Supervisor && siteId == null)
                {
                    return StatusCode(404);
                }

                PaginationRequest page = new(pageNumber, pageSize);

                var items = await _mediator.Send(new GetExpertsQuery
                {
                    Pagination = page,
                    SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                    Key = key
                });

                Response.AddPaginationHeader(items.MetaData);

                return Ok(new DefaultResponse<List<FullExpertResponse>>
                {
                    Data = items,
                    Status = 200
                });
            }

            var item = await _mediator.Send(new GetExpertByIdQuery { Id = id.Value });


            return Ok(new DefaultResponse<FullExpertResponse>
            {
                Data = item,
                Status = 200
            });

        }



        [HttpPost("post")]
        public async Task<IActionResult> Post(
            [FromBody] ExpertRequest request,
            [FromQuery] Guid? siteId = null
            )
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }
            var rs = await _mediator.Send(new AddExpertCommand
            {
                Expert = request,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
            });

            return StatusCode(201, new DefaultResponse<ExpertResponse>
            {
                Data = rs,
                Status = 200
            });
        }

        [HttpPost("add-cert")]
        public async Task<IActionResult> AddCertificate(
            [FromQuery] Guid id,
            [FromBody] ExpertCertification request,
            [FromQuery] Guid? siteId = null
            )
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            var rs = await _mediator.Send(new AddExpertCertificateCommand
            {
                Certificate = request,
                ExpertId = id,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
            });

            return StatusCode(201);
        }

        [HttpPost("add-certs-batch")]
        public async Task<IActionResult> AddCertificates(
            [FromQuery] Guid id,
            [FromBody][MaxLength(50)] AddCertRequest request,
            [FromQuery] Guid? siteId = null
            )
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            foreach ( var cert in request.Certificates)
            {
                var rs = await _mediator.Send(new AddExpertCertificateCommand
                {
                    Certificate = cert,
                    ExpertId = id,
                    SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
                });
            }

            

            return StatusCode(201);
        }

        [HttpPut("put")]
        public async Task<IActionResult> Put([Required][FromQuery] Guid id, [FromBody] ExpertRequest request)
        {

            var rs = await _mediator.Send(new UpdateExpertCommand
            {
                Id = id,
                Expert = request
            });

            return Ok(new DefaultResponse<FullExpertResponse>
            {
                Data = rs,
                Status = 200
            });
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([Required][FromQuery] Guid id)
        {
            var rs = await _mediator.Send(new DeleteExpertCommand
            {
                Id = id,
            });

            return NoContent();
        }
    }
}
