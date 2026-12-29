using HRMS.Business.DTOs.Datatable;
using HRMS.Business.DTOs.Tenant;
using HRMS.Business.Interfaces;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Entities;

namespace HRMS.Business.Repository
{
    public class TenantService : ITenantService
    {
        private readonly ITenantRepository _tenantRepository;

        public TenantService(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<ReturnResponse> CreateTenantAsync(CreateTenantDto dto)
        {
            var tenant = new Tenant
            {
                TenantCode = dto.TenantCode.Trim(),
                CompanyName = dto.CompanyName.Trim(),
                CompanyShortName = dto.CompanyShortName,
                ContactPerson = dto.ContactPerson,
                Email = dto.Email.Trim().ToLower(),
                PhoneNumber = dto.PhoneNumber,
                Website = dto.Website,
                Address = dto.Address,
                City = dto.City,
                State = dto.State,
                Country = dto.Country,
                Pincode = dto.Pincode,
                GSTNumber = dto.GSTNumber,
                PANNumber = dto.PANNumber,
                CINNumber = dto.CINNumber,
                TimeZone = dto.TimeZone,
                CurrencyCode = dto.CurrencyCode,
                SubscriptionPlanId = dto.SubscriptionPlanId,
                SubscriptionStartDate = dto.SubscriptionStartDate,
                SubscriptionEndDate = dto.SubscriptionEndDate,
                IsActive = true,
                CreatedBy = null
            };

            return await _tenantRepository.InsertAsync(tenant);
        }

        public async Task<List<TenantListDto>> GetTenantList(DataTableRequest request)
        {
            return await _tenantRepository.GetTenantListAsync(request);
        }
    }
}
