using HRMS.Business.DTOs.Datatable;
using HRMS.Business.DTOs.Tenant;
using HRMS.Entities;

namespace HRMS.Business.Interfaces
{
    public interface ITenantService
    {
        Task<ReturnResponse> CreateTenantAsync(CreateTenantDto dto);
        Task<List<TenantListDto>> GetTenantList(DataTableRequest request);
    }
}
