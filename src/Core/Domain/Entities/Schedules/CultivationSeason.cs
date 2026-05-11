using SharedDomain.Entities.Base;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.PostHarvest;
using SharedDomain.Entities.Schedules.Cultivations;
using System.ComponentModel.DataAnnotations;

namespace SharedDomain.Entities.Schedules
{
    public class CultivationSeason : BaseEntity
    {
        public Guid SiteId { get; set; }
        public Site Site { get; set; }

        public bool IsCompleted { get; set; } = false;

        public string Title { get; set; }
        [MaxLength(int.MaxValue)]
        public string Description { get; set; }

        public DateTime StartIn { get; set; }
        public DateTime EndIn { get; set; }

        
        public ICollection<ProductionDetail> Products { get; set; }
        public ICollection<Activity> Activities { get; set; }
    }
}
