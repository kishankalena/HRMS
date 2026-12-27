using HRMS.Business.DTOs;
using HRMS.Entities;

namespace HRMS.Business.Interfaces
{
    public interface ITenantService
    {
        Task<ReturnResponse> CreateTenantAsync(CreateTenantDto dto);
    }
}
