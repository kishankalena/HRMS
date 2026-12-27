using HRMS.Entities;

namespace HRMS.Data.Repositories.Interfaces
{
    public interface ITenantRepository
    {
        Task<ReturnResponse> InsertAsync(Tenant product);
    }
}