using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.FarmCultivation.Queries.Products;
using SharedApplication.Authorize.Values;
using SharedApplication.Authorize;
using SharedApplication.Pagination;
using SharedDomain.Common;
using MediatR;
using Service.FarmCultivation.DTOs.FarmProducts;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Service.FarmCultivation.Queries.Productions;
using Service.FarmCultivation.DTOs.Productions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.FarmCultivation.Controllers
{
    [Route("api/v{version:apiVersion}/farm-products")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class FarmProductsController : ControllerBase
    {
        private IMediator _mediator;
        private ILogger<FarmProductsController> _logger;

        public FarmProductsController(IMediator mediator,
            ILogger<FarmProductsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(
            [FromQuery] string? key="",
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
                _logger.LogInformation($"User {uId}({identity.ToString()}) get products");

                var items = await _mediator.Send(new GetProductsQuery
                {
                    Pagination = page,
                    SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                    Key = key
                });

                Response.AddPaginationHeader(items.MetaData);

                return Ok(new DefaultResponse<List<FarmProductResponse>>
                {
                    Data = items,
                    Status = 200
                });
            }


            var item = await _mediator.Send(new GetProductByIdQuery
            {
                Id = id.Value
            });



            return Ok(new DefaultResponse<FarmProductResponse>
            {
                Data = item,
                Status = 200
            });
        }

        [HttpGet("productions")]
        public async Task<IActionResult> GetProduction(

            [FromQuery][Required] Guid productId,
            [FromQuery] Guid? siteId = null,
            [FromHeader] int? pageNumber = null, [FromHeader] int? pageSize = null)
        {
            var identity = HttpContext.User.TryCheckIdentity(out var uId, out var sId);

            

                if (identity == SystemIdentity.Supervisor && siteId == null)
                {
                    return StatusCode(404);
                }

                PaginationRequest page = new(pageNumber, pageSize);
                _logger.LogInformation($"User {uId}({identity.ToString()}) get productions");

                var items = await _mediator.Send(new GetProductionsByProductQuery
                {
                    Pagination = page,
                    SiteId = identity == SystemIdentity.Supervisor ? siteId.Value : sId,
                    ProductId = productId,
                });

                Response.AddPaginationHeader(items.MetaData);

                return Ok(new DefaultResponse<List<ProductionResponse>>
                {
                    Data = items,
                    Status = 200
                });


        }


    }

    
}
