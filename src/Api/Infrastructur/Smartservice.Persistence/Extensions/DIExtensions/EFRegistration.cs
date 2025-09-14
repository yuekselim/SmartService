using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartService.Application.Interfaces.EFRepositories;
using SmartService.Application.Interfaces.EFUnitOfWork;
using SmartService.Persistence.Repositories.EFRepositories;
using SmartService.Persistence.Repositories.EFUnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Persistence.Extensions.DIExtensions
{
    public static class EFRegistration
    {
        public static IServiceCollection AddEFPersistennceConfiguration(this IServiceCollection services)
        {          
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IDestinationRepository, DestinationRepository>();
            services.AddScoped<IRouteRepository, RouteRepository>();
            services.AddScoped<IRequestLogRepository, RequestLogRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
