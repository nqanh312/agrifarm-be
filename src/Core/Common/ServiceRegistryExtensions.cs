using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SharedApplication
{
    // Extension methods for registering shared application services
    public static class ServiceRegistryExtensions
    {
        // Register MediatR, AutoMapper, and Swagger Newtonsoft support for the given assembly
        public static IServiceCollection AddSharedApplication<T>(this IServiceCollection services)
        {
            var applicationAssembly = typeof(T).Assembly;
            services.AddMediatR(applicationAssembly);
            services.AddAutoMapper(applicationAssembly);
            services.AddSwaggerGenNewtonsoftSupport();

            return services;
        }
    }
}
