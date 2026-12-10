using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using eCommerce.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation.AspNetCore;
using eCommerce.Core.DTO;

namespace eCommerce.Core
{
    /// <summary>
    /// Extension method to add Core services to the dependancy injection container 
    /// </summary>
    /// <param name="services"></param>
    /// <return></return>
    public static class DependancyInjection
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddTransient<IUsersService, UsersService>();
            services.AddValidatorsFromAssemblyContaining<LoginRequest>();
            services.AddValidatorsFromAssemblyContaining<RegisterRequest>();
            return services;
            

        }
    }
}
