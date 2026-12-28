using HRMS.Business.DTOs;
using HRMS.Business.Interfaces;
using HRMS.Common.Enums;
using HRMS.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommanController : Controller
    {
        private readonly ICommanService _commanService;
        public CommanController(ICommanService commanService)
        {
            _commanService = commanService;
        }

        [HttpPost]
        public async Task<IActionResult> State()
        {
            var result = await _commanService.GetState();

            return result != null ? Ok(new ReturnResponse
            {
                Status = (int)ReturnStatus.Success,
                Message = "States retrieved successfully",
                Data = result
            }) : BadRequest(new ReturnResponse
            {
                Status = (int)ReturnStatus.Failure,
                Message = "Failed to retrieve states",
                Data = null
            });
        }
    }
}
