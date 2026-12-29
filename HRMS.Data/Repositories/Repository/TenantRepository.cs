using Dapper;
using HRMS.Business.DTOs.Datatable;
using HRMS.Business.DTOs.Tenant;
using HRMS.Data.Connection;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Data.StoredProcedures;
using HRMS.Entities;
using System.Data;

namespace HRMS.Data.Repositories.Repository
{
    public class TenantRepository : ITenantRepository
    {
        private readonly IDbConnectionFactory _factory;

        public TenantRepository(IDbConnectionFactory factory) => _factory = factory;

        public async Task<List<TenantListDto>> GetTenantListAsync(DataTableRequest request)
        {
            IEnumerable<TenantListDto> tenantListDto = new List<TenantListDto>();
            using var conn = _factory.CreateConnection();

            var p = new DynamicParameters();

            p.Add("@Draw", request.Draw);
            p.Add("@Start", request.Start);
            p.Add("@Length", request.Length);
            p.Add("@SearchValue", request.Search?.Value ?? string.Empty);
            p.Add("@SortColumn", "CompanyName");
            p.Add("@SortDirection", "ASC");
            tenantListDto = await conn.QueryAsync<TenantListDto>("dbo.SP_GetTenantLists", commandType: CommandType.StoredProcedure);
            return tenantListDto.ToList();
        }

        public async Task<ReturnResponse> InsertAsync(Tenant tenant)
        {
            try
            {
                using var conn = _factory.CreateConnection();
                var p = new DynamicParameters();
                p.Add("@TenantCode", tenant.TenantCode);
                p.Add("@CompanyName", tenant.CompanyName);
                p.Add("@CompanyShortName", tenant.CompanyShortName);
                p.Add("@ContactPerson", tenant.ContactPerson);
                p.Add("@Email", tenant.Email);
                p.Add("@PhoneNumber", tenant.PhoneNumber);
                p.Add("@Website", tenant.Website);
                p.Add("@Address", tenant.Address);
                p.Add("@City", tenant.City);
                p.Add("@State", tenant.State);
                p.Add("@Country", tenant.Country);
                p.Add("@Pincode", tenant.Pincode);
                p.Add("@GSTNumber", tenant.GSTNumber);
                p.Add("@PANNumber", tenant.PANNumber);
                p.Add("@CINNumber", tenant.CINNumber);
                p.Add("@LogoPath", tenant.LogoPath);
                p.Add("@TimeZone", tenant.TimeZone);
                p.Add("@CurrencyCode", tenant.CurrencyCode);
                p.Add("@SubscriptionPlanId", tenant.SubscriptionPlanId);
                p.Add("@SubscriptionStartDate", tenant.SubscriptionStartDate);
                p.Add("@SubscriptionEndDate", tenant.SubscriptionEndDate);
                p.Add("@IsActive", tenant.IsActive);
                p.Add("@CreatedBy", null);

                return await conn.QueryFirstAsync<ReturnResponse>(TenantSp.CreateTenant, p, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                ReturnResponse returnResponse = new ReturnResponse
                {
                    Status = 500,
                    Message = $"An error occurred while inserting the tenant: {ex.Message}",
                    Data = null
                };
                return returnResponse;
            }
        }
    }
}
