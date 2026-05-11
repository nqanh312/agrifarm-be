using Infrastructure.FarmCultivation.Contexts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using SharedApplication.Persistence;
using SharedApplication.MultiTenant;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.FarmComponents;
using Microsoft.AspNetCore.Builder;
using Newtonsoft.Json;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedApplication.Times;
using Infrastructure.Common.Replication;
using SharedDomain.Defaults.Temps;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Entities.Users;
using SharedDomain.Entities.Training;

namespace Infrastructure.FarmCultivation
{
    public static class ServiceRegistryExtensions
    {
        public static IServiceCollection AddInfras(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDefaultSQLDB<CultivationContext>(configuration)
                    .AddMultiTenant(configuration);

            services
                    .AddSQLRepo<CultivationContext, CultivationSeason>()
                    .AddSQLRepo<CultivationContext, ProductionDetail>()
                    .AddSQLRepo<CultivationContext, FarmProduct>()
                    .AddSQLRepo<CultivationContext, ExpertInfo>()
                    //.AddSQLRepo<CultivationContext, HarvestProduct>()
                    .AddSQLRepo<CultivationContext, BaseComponent>()
                    .AddSQLRepo<CultivationContext, FarmSoil>()
                    .AddSQLRepo<CultivationContext, FarmSeed>()
                    .AddSQLRepo<CultivationContext, Activity>()
                    .AddSQLRepo<CultivationContext, Tag>()
                    .AddSQLRepo<CultivationContext, AdditionOfActivity>()
                    .AddSQLRepo<CultivationContext, ActivityMaterial>()
                    .AddSQLRepo<CultivationContext, HarvestDetail>()
                    .AddSQLRepo<CultivationContext, TrainingDetail>()
                    .AddSQLRepo<CultivationContext, TreatmentDetail>()
                    .AddSQLRepo<CultivationContext, ActivityParticipant>()
                    .AddSQLRepo<CultivationContext, MinimalUserInfo>()
                    ;

            services.AddMediatrHandlersExplicitly();

            return services;
        }

        public static IServiceCollection AddMediatrHandlersExplicitly(this IServiceCollection services)
        {
            services
                .AddComponentReplicateCommand<FarmSoil, CultivationContext>()
                .AddComponentReplicateCommand<FarmSeed, CultivationContext>()
                .AddComponentReplicateCommand<FarmEquipment, CultivationContext>()
                .AddComponentReplicateCommand<FarmWater, CultivationContext>()
                .AddComponentReplicateCommand<FarmPesticide, CultivationContext>()
                .AddComponentReplicateCommand<FarmFertilize, CultivationContext>()
                .AddEntityReplicateCommand<MinimalUserInfo, CultivationContext>()

                ;

            return services;
        }

        public static IApplicationBuilder SeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CultivationContext>();

            db.Database.EnsureCreated();
            if (!db.Seasons.Any())
            {


                db.Components.AddRange(TempData.Land1, TempData.Land2, TempData.Land3);
                db.Components.AddRange(TempData.Equipments);
                db.Components.AddRange(TempData.Seed1, TempData.Seed2);
                db.Experts.AddRange(TempData.Experts);
                db.Seasons.AddRange(TempData.Season1, TempData.Season2);
                db.Products.AddRange(TempData.Products);
                db.Productions.AddRange(TempData.Productions);

                
                db.Activities.AddRange(
                    TempData.Activity1,
                    TempData.Activity2,
                    TempData.Activity3,
                    TempData.Activity4
                    );

                db.SaveChanges();
            }


            return app;
        }

    }
}
