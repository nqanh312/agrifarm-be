using EventBus.Defaults;
using EventBus.Events.Messages;
using MassTransit;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Users;

namespace EventBus.Utils
{
    public static class ReplicateDataHelperExtensions
    {
        public static async Task<IPublishEndpoint> ReplicateUser(this IPublishEndpoint bus, Member data, EventState state)
        {
            var message = new IntegrationEvent<MinimalUserInfo>(
                new()
                {
                    AvatarImg = data.AvatarImg,
                    FullName = $"{data.FirstName} {data.LastName}",
                    Id = data.Id,
                    SiteId = data.SiteId,
                    UserName = data.UserName,
                },
                state
            );

            await bus.Publish(message);

            return bus;
        }

        public static async Task<IPublishEndpoint> ReplicateFarm(this IPublishEndpoint bus, Site data, EventState state)
        {
            var message = new IntegrationEvent<Site>(
                new()
                {
                    Id = data.Id,
                    Name = data.Name,
                    IsActive = data.IsActive,
                    SiteCode = data.SiteCode,
                    AvatarImg = data.AvatarImg,
                    LogoImg = data.LogoImg
                     
                },
                state
            );

            await bus.Publish(message);

            return bus;
        }

        public static async Task<IPublishEndpoint> ReplicateSeason(this IPublishEndpoint bus, CultivationSeason data, EventState state)
        {
            var message = new IntegrationEvent<CultivationSeason>(
                new()
                {
                    Id = data.Id,
                    Title = data.Title,
                    StartIn = data.StartIn,
                    EndIn = data.EndIn,
                    SiteId= data.SiteId,
                    

                },
                state
            );

            await bus.Publish(message);

            return bus;
        }

        public static async Task<IPublishEndpoint> ReplicateSoil(this IPublishEndpoint bus, FarmSoil data, EventState state)
        {
            var message = new IntegrationEvent<FarmSoil>(
                new()
                {
                    Id = data.Id,
                    Name = data.Name,
                    SiteId = data.SiteId,
                    IsConsumable = data.IsConsumable,

                },
                state
            );

            await bus.Publish(message);

            return bus;
        }

        public static async Task<IPublishEndpoint> ReplicateSeed(this IPublishEndpoint bus, FarmSeed data, EventState state)
        {
            var message = new IntegrationEvent<FarmSeed>(
                new()
                {
                    Id = data.Id,
                    Name = data.Name,
                    SiteId = data.SiteId,
                    IsConsumable = data.IsConsumable,

                },
                state
            );

            await bus.Publish(message);

            return bus;
        }
        
        public static async Task<IPublishEndpoint> ReplicatePesticide(this IPublishEndpoint bus, FarmPesticide data, EventState state)
        {
            var message = new IntegrationEvent<FarmPesticide>(
                new()
                {
                    Id = data.Id,
                    Name = data.Name,
                    SiteId = data.SiteId,
                    IsConsumable = data.IsConsumable,
                },
                state
            );

            await bus.Publish(message);

            return bus;
        }
        
        public static async Task<IPublishEndpoint> ReplicateFertilize(this IPublishEndpoint bus, FarmFertilize data, EventState state)
        {
            var message = new IntegrationEvent<FarmFertilize>(
                new()
                {
                    Id = data.Id,
                    Name = data.Name,
                    SiteId = data.SiteId,
                    IsConsumable = data.IsConsumable,
                },
                state
            );

            await bus.Publish(message);

            return bus;
        }

        public static async Task<IPublishEndpoint> ReplicateWaterSource(this IPublishEndpoint bus, FarmWater data, EventState state)
        {
            var message = new IntegrationEvent<FarmWater>(
                new()
                {
                    Id = data.Id,
                    Name = data.Name,
                    SiteId = data.SiteId,
                    IsConsumable = data.IsConsumable,

                },
                state
            );

            await bus.Publish(message);

            return bus;
        }

        public static async Task<IPublishEndpoint> ReplicateEquipment(this IPublishEndpoint bus, FarmEquipment data, EventState state)
        {
            var message = new IntegrationEvent<FarmEquipment>(
                new()
                {
                    Id = data.Id,
                    Name = data.Name,
                    SiteId = data.SiteId,
                    IsConsumable = data.IsConsumable,
                    Available = data.Available,
                },
                state
            );

            
            
            await bus.Publish(message);

            return bus;
        }

    }
}
