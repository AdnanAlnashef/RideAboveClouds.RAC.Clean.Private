using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.MappingProfiles;
using RideAboveClouds.RAC.Application.Services;

namespace RideAboveClouds.RAC.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(typeof(TripProfile));

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();

            //services.AddAutoMapper(typeof(GetUserListQueryHandler).Assembly);

            //zain and rayan were here  :);

            //services.AddMediatR(typeof(GetUserListQueryHandler).Assembly);

            return services;
        }
    }
}
