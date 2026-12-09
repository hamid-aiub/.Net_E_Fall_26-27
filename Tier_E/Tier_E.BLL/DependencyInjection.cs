
using Microsoft.Extensions.DependencyInjection;
using Tier_E.BLL.Services;
using Tier_E.DAL;

namespace Tier_E.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
