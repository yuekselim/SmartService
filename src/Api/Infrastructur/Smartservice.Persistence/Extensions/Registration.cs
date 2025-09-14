using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SmartService.Persistence.Extensions
{
    public static class Registration
    {
        public static IServiceCollection AddContextRegistration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SmartServiceContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("BlueCore");
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(SmartServiceContext).Assembly.GetName().Name).EnableRetryOnFailure();
                });
            });

            return services;
        }
    }
}
