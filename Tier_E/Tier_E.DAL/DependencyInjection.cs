using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tier_E.DAL.EF;
using Tier_E.DAL.Repositories;

namespace Tier_E.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}
