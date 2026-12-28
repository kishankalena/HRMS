using HRMS.Business.Interfaces;
using HRMS.Business.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS.Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<ICommanService, CommanService>();
            return services;
        }
    }
}
