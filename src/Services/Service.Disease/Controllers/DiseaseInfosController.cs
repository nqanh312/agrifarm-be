using Asp.Versioning;
using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Disease.Commands;
using Service.Disease.DTOs;
using Service.Disease.Queries;
using SharedDomain.Defaults;
using Pagination = Service.Disease.DTOs.Pagination;
using PaginationDefault = SharedDomain.Defaults.Pagination;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Service.Disease.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/disease/disease-info/")]
    [ApiVersion("1.0")]
    // Controller for disease information records
    public class DiseaseInfosController : ControllerBase
    {
        private IMediator _mediator;

        public DiseaseInfosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET endpoint for retrieving disease info with pagination and search
        [Authorize(Roles = Roles.SuperAdmin)]
        [HttpGet("get")]
        public async Task<IActionResult> Get([FromQuery] DiseaseInfoRequest request)
        {
            DiseaseInfoResponse response = new DiseaseInfoResponse();
            // Query all records matching filters
            var rsAll = await _mediator.Send(new GetDiseaseInfoQuery
            {
                keyword = request.keyword,
                searchDateFrom = request.searchDateFrom,
                searchDateTo = request.searchDateTo
            });
            // If records found, apply pagination
            if (rsAll.Count() > 0)
            {
                if (request.perPage == 0)
                {
                    request.perPage = (int)PaginationDefault.perPage;
                }
                if (request.pageId == 0)
                {
                    request.pageId = (int)PaginationDefault.pageId;
                }
                // Query paginated results
                var rsSearch = await _mediator.Send(new GetDiseaseInfoQuery
                {
                    keyword = request.keyword,
                    searchDateFrom = request.searchDateFrom,
                    searchDateTo = request.searchDateTo,
                    perPage = request.perPage,
                    pageId = request.pageId,
                    getAllDataFlag = false
                });
                response.data = rsSearch;
                response.Pagination = new Pagination
                {
                    totalRecord = rsAll.Count(),
                    perPage = request.perPage,
                    pageId = request.pageId
                };
                response.statusCode = Ok().StatusCode;
            }
            // If no records found, return 204
            if (response.Pagination.totalRecord == 0)
            {
                response.statusCode = NoContent().StatusCode;
                response.message = new List<string> {
                    "Data not found!"
                };
            }
            return Ok(response);
        }

        // GET: api/<DiseaseInfosController>
        //[Authorize(Roles = Roles.SuperAdmin)]
        [HttpGet("get-by-id")]
        [Authorize]
        public async Task<IActionResult> GetById([FromQuery] Guid id)
        {
            // Get by id
            DiseaseInfoDetailResponse response = new DiseaseInfoDetailResponse();
            var rs = await _mediator.Send(new GetDiseaseInfoByIdQuery
            {
                DiseaseId = id
            });
            if (rs != null)
            {
                response.data = rs;
                response.statusCode = Ok().StatusCode;
            }
            else
            {
                response.statusCode = NoContent().StatusCode;
                response.message = new List<string> {
                    "Data not found!"
                };
            }
            return Ok(response);
        }


        [HttpPost("add")]
        [Authorize(Roles = Roles.SuperAdmin)]
        public async Task<IActionResult> InsertDisease([FromBody] DiseaseInfoInsertRequest request)
        {
            DiseaseInfoInsertResponse response = new DiseaseInfoInsertResponse();
            try
            {
                var rs = await _mediator.Send(new CreateDiseaseInfoCommand
                {
                    DiseaseName = request.DiseaseName!,
                    Symptoms = request.Symptoms!,
                    Cause = request.Cause!,
                    PreventiveMeasures = request.PreventiveMeasures!,
                    Suggest = request.Suggest!,
                    CreateBy = request.CreateBy
                });
                if (rs == null)
                {
                    response.statusCode = NoContent().StatusCode;
                    response.message = new List<string>
                    {
                        "Insert fail!"
                    };
                }
                else
                {
                    response.statusCode = Ok().StatusCode;
                }
            }
            catch (Exception)
            {
                response.statusCode = NoContent().StatusCode;
                response.message = new List<string>
                {
                    "Insert fail!"
                };
            }
            return Ok(response);
        }

        [HttpPut("edit-disease")]
        [Authorize(Roles = Roles.SuperAdmin)]
        public async Task<IActionResult> UpdateDisease([FromBody] DiseaseInfoUpdateRequest request)
        {
            DiseaseInfoUpdateResponse response = new DiseaseInfoUpdateResponse();
            try
            {
                var rs = await _mediator.Send(new UpdateDiseaseInfoCommand
                {
                    Id = request.Id,
                    DiseaseName = request.DiseaseName!,
                    Symptoms = request.Symptoms!,
                    Cause = request.Cause!,
                    PreventiveMeasures = request.PreventiveMeasures!,
                    Suggest = request.Suggest!,
                    UpdateBy = request.UpdateBy
                }) ;
                if (rs == null)
                {
                    response.statusCode = NoContent().StatusCode;
                    response.message = new List<string>
                    {
                        "Invalid id!"
                    };
                }
                else
                {
                    response.statusCode = Ok().StatusCode;
                }
            }
            catch (Exception)
            {
                response.statusCode = NoContent().StatusCode;
                response.message = new List<string>
                {
                    "Update fail!"
                };
            }
            return Ok(response);
        }

        [HttpDelete("delete")]
        [Authorize(Roles = Roles.SuperAdmin)]
        public async Task<IActionResult> DeleteDisease([FromQuery] Guid id)
        {

            DiseaseInfoDeleteResponse response = new DiseaseInfoDeleteResponse();
            try
            {
                var rs = await _mediator.Send(new DeleteDiseaseInfoCommand
                {
                    Id = id,
                });
                if (rs == null)
                {
                    response.statusCode = NoContent().StatusCode;
                    response.message = new List<string>
                    {
                        "Invalid id!"
                    };
                }
                else
                {
                    response.statusCode = Ok().StatusCode;
                }
            }
            catch (Exception)
            {
                response.statusCode = NoContent().StatusCode;
                response.message = new List<string>
                {
                    "Delete fail!"
                };
            }
            return Ok(response);
        }
    }
}
