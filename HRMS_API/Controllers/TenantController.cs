using HRMS.Business.DTOs;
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
        public async Task<IActionResult> CreateTenant([FromBody] CreateTenantDto tenantDto)
        {
            var result = await _tenantService.CreateTenantAsync(tenantDto);
            return result != null ? Ok(result) : BadRequest(new ReturnResponse
            {
                Status = (int)ReturnStatus.Failure,
                Message = "Failed to retrieve states",
                Data = null
            });
        }
    }
}
