using SharedDomain.Entities.Base;
using SharedDomain.Entities.FarmComponents;

namespace SharedDomain.Entities.Schedules.Additions
{
    public class ActivityMaterial : BaseEntity
    {
        public Guid ActivityId { get; set; }
        public Activity Activity { get; set; }
        public Guid ComponentId { get; set; }
        public BaseComponent Component { get; set; }
        public double UseValue { get; set; }
        public string Unit { get; set; }

    }
}
