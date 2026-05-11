using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedDomain.Entities.FarmComponents;

using SharedApplication.MultiTenant;
using SharedApplication.Persistence;
using SharedDomain.Entities.PreHarvest;
using Infrastructure.Supply.Contexts;
using Microsoft.AspNetCore.Builder;
using SharedDomain.Repositories.Base;
using Infrastructure.Common.Replication;
using SharedDomain.Defaults.Temps;

namespace Infrastructure.Supply
{
    public static class ServiceRegistryExtensions
    {
        public static IServiceCollection AddInfras(this IServiceCollection services, IConfiguration configuration)
        {

            services
                .AddMultiTenant(configuration)
                .AddDefaultSQLDB<SupplyContext>(configuration);

            services
                    .AddSQLRepo<SupplyContext, Supplier>()
                    .AddSQLRepo<SupplyContext, SupplyDetail>()
                    .AddSQLRepo<SupplyContext, BaseComponent>()
                    ;

            services.AddMediatrHandlersExplicitly();

            return services;
        }

        public static IServiceCollection AddMediatrHandlersExplicitly(this IServiceCollection services)
        {
            services
                .AddComponentReplicateCommand<FarmSoil, SupplyContext>()
                .AddComponentReplicateCommand<FarmSeed, SupplyContext>()
                .AddComponentReplicateCommand<FarmEquipment, SupplyContext>()
                .AddComponentReplicateCommand<FarmWater, SupplyContext>()
                .AddComponentReplicateCommand<FarmPesticide, SupplyContext>()
                .AddComponentReplicateCommand<FarmFertilize, SupplyContext>()
                
                ;

            return services;
        }

        public static IApplicationBuilder SeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            
            var db = scope.ServiceProvider.GetRequiredService<SupplyContext>();
            var unit = scope.ServiceProvider.GetRequiredService<IUnitOfWork<SupplyContext>>();

            if(!db.Suppliers.Any())
            {
                

                db.Components.AddRange(TempData.Equipments[0],
                    TempData.Seed1, TempData.Seed1, 
                    TempData.Land1, TempData.Land2, TempData.Land3
                    );

                var suppliers = new Supplier[]
                {
                    new()
                    {
                        Name = "Store 01",
                        Address = "So 5 Can Tho",
                        CreatedByFarmId = new Guid(TempData.FarmId)
                    },
                    new()
                    {
                        Name = "Store 02",
                        Address = "So 7 Can Tho",
                        CreatedByFarmId = new Guid(TempData.FarmId)
                    }
                };

                db.Suppliers.AddRange(suppliers);

                db.SupplyDetails.AddRange(new SupplyDetail[]
                {
                    new()
                    {
                        ComponentId = TempData.Equipments[0].Id,
                        Content = $"Add test component {TempData.Equipments[0].Name}.",
                        Quantity = 1000,
                        Unit = "item",
                        UnitPrice = 5000,
                        SupplierId = suppliers[0].Id,
                        SiteId = new Guid(TempData.FarmId)
                    },
                    new()
                    {
                        ComponentId = TempData.Equipments[1].Id,
                        Content = $"Add test component {TempData.Equipments[1].Name}.",
                        Quantity = 1,
                        Unit = "item",
                        UnitPrice = 5000,
                        SupplierId = suppliers[1].Id,
                        SiteId = new Guid(TempData.FarmId)
                    }

                });

                unit.SaveChangesAsync().Wait();
            }

            

            return app;
        }
    }
}
