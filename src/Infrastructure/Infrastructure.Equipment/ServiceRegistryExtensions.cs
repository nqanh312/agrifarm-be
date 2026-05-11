using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedDomain.Entities.FarmComponents;
using SharedApplication.Persistence;
using SharedApplication.MultiTenant;
using Infrastructure.Equipment.Contexts;
using Microsoft.AspNetCore.Builder;
using Newtonsoft.Json;
using SharedDomain.Defaults.Temps;

namespace Infrastructure.Equipment
{
    public static class ServiceRegistryExtensions
    {
        public static IServiceCollection AddInfras(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddMultiTenant(configuration)
                .AddDefaultSQLDB<FarmEquipmentContext>(configuration);

            services.AddSQLRepo<FarmEquipmentContext, FarmEquipment>()
                    .AddSQLRepo<FarmEquipmentContext, Site>()
                    .AddSQLRepo<FarmEquipmentContext, ComponentState>()
                    ;


            return services;
        }

        public static IApplicationBuilder SeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<FarmEquipmentContext>();

            db.Database.EnsureCreated();
            if (!db.Sites.Any(e => e.Id.ToString() == TempData.FarmId))
            {

                db.Sites.AddRange(TempData.Farm1, TempData.Farm2);


                db.FarmEquipments.AddRange(TempData.Equipments);

                db.SaveChanges();
            }


            return app;
        }
    }
}
