using HRMS.Business.DTOs.Datatable;
using HRMS.Business.DTOs.Tenant;
using HRMS.Entities;

namespace HRMS.Data.Repositories.Interfaces
{
    public interface ITenantRepository
    {
        Task<ReturnResponse> InsertAsync(Tenant product);

        Task<List<TenantListDto>> GetTenantListAsync(DataTableRequest request);
    }
}