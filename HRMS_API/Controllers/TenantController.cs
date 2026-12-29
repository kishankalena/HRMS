using HRMS.Business.DTOs.Datatable;
using HRMS.Business.DTOs.Tenant;
using HRMS.Business.Interfaces;
using HRMS.Common.Enums;
using HRMS.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TenantController : Controller
    {
        private readonly ITenantService _tenantService;
        public TenantController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        [HttpPost]
        [Route("GetTenantList")]
        public async Task<IActionResult> GetTenantList([FromBody] DataTableRequest request)
        {
            if (request == null)
                return BadRequest("Request is null.");

            var result = await _tenantService.GetTenantList(request);

            if (result == null)
                return BadRequest("Tenant service returned null.");

            return Ok(new ReturnResponse
            {
                Status = (int)ReturnStatus.Success,
                Message = "Tenant records retrieved successfully",
                Data = result
            });
        }

        [HttpPost]
        [Route("CreateTenant")]
        public async Task<IActionResult> CreateTenant([FromBody] CreateTenantDto tenantDto)
        {
            var result = await _tenantService.CreateTenantAsync(tenantDto);
            return result != null ? Ok(result) : BadRequest(new ReturnResponse
            {
                Status = (int)ReturnStatus.Failure,
                Message = "Failed to create tenant",
                Data = null
            });
        }
    }
}
