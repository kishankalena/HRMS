using HRMS.Data.Connection;
using HRMS.Data.Repositories.Interfaces;
using HRMS.Data.Repositories.Repository;
using HRMS.Data.UnitOfWork;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS.Data
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataService(this IServiceCollection services, IConfiguration config)
        {
            var cs = config.GetConnectionString("DefaultConnection");
            services.AddSingleton<IDbConnectionFactory>(new SqlConnectionFactory(cs));
            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<IStateRepository, StateRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            return services;
        }
    }
}
