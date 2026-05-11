using MediatR;
using Microsoft.AspNetCore.Mvc;
using Service.FarmCultivation.Queries.Products;
using SharedDomain.Common;
using System.ComponentModel.DataAnnotations;

using SharedApplication.Pagination;
using Service.FarmCultivation.Commands.Products;
using Asp.Versioning;
using SharedApplication.Authorize;
using SharedApplication.Authorize.Values;
using Microsoft.AspNetCore.Authorization;
using System.Security.Principal;
using Service.FarmCultivation.Commands.Productions;
using Service.FarmCultivation.Queries.Productions;
using Service.FarmCultivation.DTOs.Productions;

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/products")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class HarvestProductsController : ControllerBase
    {
        private IMediator _mediator;
        private ILogger<HarvestProductsController> _logger;

        public HarvestProductsController(IMediator mediator, 
            ILogger<HarvestProductsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(
            [FromQuery][Required] Guid seasonId,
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
                _logger.LogInformation($"User {uId}({identity.ToString()}) get products of {seasonId}");

                var items = await _mediator.Send(new GetProductionsQuery
                {
                    Pagination = page,
                    SeasonId = seasonId,
                    SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
                });

                Response.AddPaginationHeader(items.MetaData);

                return Ok(new DefaultResponse<List<ProductionFullResponse>>
                {
                    Data = items,
                    Status = 200
                });
            }

            
            var item = await _mediator.Send(new GetProductionByIdQuery
            {
                Id = id.Value
            });



            return Ok(new DefaultResponse<ProductionFullResponse>
            {
                Data = item,
                Status = 200
            });
        }


        [HttpPost("post")]
        public async Task<IActionResult> Post(
            [FromQuery][Required] Guid seasonId,
            [FromBody] ProductionRequest request,
            [FromQuery] Guid? siteId
            )
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);
            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            var rs = await _mediator.Send(new CreateProductionCommand
            {
                Production = request,
                SeasonId = seasonId,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId
            });


            return StatusCode(201, new DefaultResponse<ProductionFullResponse>
            {
                Data = rs,
                Status = 201
            });
        }



        [HttpPut("harvest")]
        public async Task<IActionResult> Harvest([Required][FromQuery] Guid id, [FromBody] HarvestRequest request)
        {
            var rs = await _mediator.Send(new HarvestProductCommand
            {
                Id = id,
                Harvest = request
            });

            return Accepted(
                new DefaultResponse<string>
                {
                    Data = "success",
                    Status = 202
                }
            );
        }


        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([Required][FromQuery] Guid id)
        {
            await _mediator.Send(new DeleteProductionCommand 
            {
                Id = id 
            });

            return NoContent();
        }


        [HttpGet("cult-record")]
        public async Task<IActionResult> GetCultiRecord(
            [FromQuery] DateTime? start=null, [FromQuery] DateTime? end=null,
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);



            if (identity == SystemIdentity.Supervisor && siteId == null)
            {
                return StatusCode(404);
            }

            PaginationRequest page = new(pageNumber, pageSize);
            //_logger.LogInformation($"User {uId}({identity.ToString()}) get productions");

            var items = await _mediator.Send(new GetAllProductionsQuery
            {
                Pagination = page,
                SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                Start= start,
                End = end
            });

            Response.AddPaginationHeader(items.Productions.MetaData);

            return Ok(new DefaultResponse<CultivationResponse>
            {
                Data = items,
                Status = 200
            });


        }
    }
}
