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

        [HttpGet]
        [Route("State")]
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

        [HttpGet]
        [Route("City")]
        public async Task<IActionResult> City(int StateId)
        {
            var result = await _commanService.GetCity(StateId);

            return result != null ? Ok(new ReturnResponse
            {
                Status = (int)ReturnStatus.Success,
                Message = "Cities retrieved successfully",
                Data = result
            }) : BadRequest(new ReturnResponse
            {
                Status = (int)ReturnStatus.Failure,
                Message = "Failed to retrieve cities",
                Data = null
            });
        }
    }
}
