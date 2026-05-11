using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.FarmSite.Commands.Documents;
using Service.FarmSite.DTOs.Documents;
using Service.FarmSite.Queries.Documents;
using SharedApplication.Authorize;
using SharedApplication.Authorize.Values;
using SharedApplication.Pagination;
using SharedDomain.Common;
using System.ComponentModel.DataAnnotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmSite.Controllers
{
    [Authorize]
    [Route("api/v{version:apiVersion}/docs")]
    [ApiVersion("1.0")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private IMediator _mediator;

        public DocumentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(
            [FromQuery] string? key = "",
            [FromQuery] Guid? id = null,
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null
            )
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            if (id == null)
            {
                if (identity == SystemIdentity.Supervisor && siteId == null)
                {
                    return NotFound();
                }

                PaginationRequest page = new(pageNumber, pageSize);

                var items = await _mediator.Send(new GetDocumentsQuery
                {
                    Pagination = page,
                    SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                    Key = key
                });

                Response.AddPaginationHeader(items.MetaData);

                return Ok(new DefaultResponse<List<DocumentResponse>>
                {
                    Data = items,
                    Status = 200
                });
            }

            var item = await _mediator.Send(new GetDocumentByIdQuery { Id = id.Value });


            return Ok(new DefaultResponse<DocumentResponse>
            {
                Data = item,
                Status = 200
            });

        }


        [HttpPost("post")]
        public async Task<IActionResult> Post(
            [FromBody] DocumentRequest request,
            [FromQuery] Guid? siteId = null
            )
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return NotFound();
            }

            var rs = await _mediator.Send(new AddDocumentCommand
            {
                Document = request,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
            });

            return StatusCode(201, new DefaultResponse<DocumentResponse>
            {
                Data = rs,
                Status = 201
            });
        }



        [HttpPut("put")]
        public async Task<IActionResult> Put([Required][FromQuery] Guid id,
            [FromBody] DocumentRequest request)
        {

            var rs = await _mediator.Send(new UpdateDocumentCommand
            {
                Id = id,
                Document = request
            });

            return Ok(new DefaultResponse<DocumentResponse>
            {
                Data = rs,
                Status = 200
            });
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([Required][FromQuery] Guid id)
        {
            var rs = await _mediator.Send(new DeleteDocumentCommand
            {
                Id = id,
            });

            return NoContent();
        }
    }
}
