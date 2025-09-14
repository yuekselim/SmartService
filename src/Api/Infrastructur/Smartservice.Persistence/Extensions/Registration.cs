using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartService.Application.Interfaces.EFRepositories;
using SmartService.Application.Interfaces.EFUnitOfWork;
using SmartService.Persistence.Repositories.EFRepositories;
using SmartService.Persistence.Repositories.EFUnitOfWork;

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
