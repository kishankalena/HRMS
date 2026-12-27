using Dapper;
using HRMS.Data.Connection;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Data.StoredProcedures;
using HRMS.Entities;
using System.Data;

namespace HRMS.Data.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly IDbConnectionFactory _factory;

        public TenantRepository(IDbConnectionFactory factory) => _factory = factory;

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
