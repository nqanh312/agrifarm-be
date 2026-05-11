using Microsoft.EntityFrameworkCore;
using SharedApplication.Persistence;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Cultivations;
using Infrastructure.FarmCultivation.Config;
using SharedApplication.Persistence.Configs;
using SharedDomain.Entities.FarmComponents.Others;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Entities.Users;
using SharedDomain.Entities.Training;
using SharedDomain.Defaults.Temps;

namespace Infrastructure.FarmCultivation.Contexts
{
    public class CultivationContext : MultiSiteDbContext
    {
        public CultivationContext(DbContextOptions options) : base(options)
        {
        }


        public DbSet<CultivationSeason> Seasons { get; set; }
        //public DbSet<HarvestProduct> Products { get; set; }
        public DbSet<ProductionDetail> Productions { get; set; }
        public DbSet<FarmProduct> Products { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<ActivityMaterial> ActivityMaterials { get; set; }
        public DbSet<HarvestDetail> HarvestDetails { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<AdditionOfActivity> Additions { get; set; }
        public DbSet<ActivityParticipant> ActivityParticipants { get; set; }
        public DbSet<MinimalUserInfo> Participants { get; set; }
        public DbSet<TrainingDetail> TrainingDetails { get; set; }
        public DbSet<TreatmentDetail> TreatmentDetails { get; set; }
        public DbSet<AssessmentDetail> AssessmentDetails { get; set; }
        public DbSet<BaseComponent> Components { get; set; }
        public DbSet<ExpertInfo> Experts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //modelBuilder.Entity<ActivityMaterial>().ToTable(nameof(ActivityMaterials));
            //modelBuilder.Entity<ActivityLog>().ToTable(nameof(ActivityLogs));
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ComponentConfig).Assembly);
            modelBuilder.Entity<AdditionOfActivity>().UseTpcMappingStrategy();

            modelBuilder.Ignore<Site>();
            modelBuilder.Ignore<ComponentDocument>();
            //modelBuilder.Ignore<ExpertInfo>();
            modelBuilder.Ignore<TrainingContent>();
            modelBuilder.Ignore<ComponentProperty>();
            modelBuilder.Ignore<ComponentState>();
            ReduceComponent(modelBuilder);


        }

        private void ReduceComponent(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FarmFertilize>().ExtractFertilize();
            modelBuilder.Entity<FarmPesticide>().ExtractPesticide();
            modelBuilder.Entity<FarmSeed>().ExtractSeed();
            modelBuilder.Entity<FarmEquipment>().ExtractEquipment();
            modelBuilder.Entity<FarmWater>().ExtractWater();
            modelBuilder.Entity<FarmSoil>().ExtractSoil();
            //modelBuilder.Entity<FarmProduct>().ExtractProduct();

        }
    }
}
