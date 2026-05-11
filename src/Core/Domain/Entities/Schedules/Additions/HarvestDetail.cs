using SharedDomain.Entities.Schedules.Cultivations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDomain.Entities.Schedules.Additions
{
    public class HarvestDetail: AdditionOfActivity
    {
        public HarvestDetail() {
            AdditionType = Defaults.AdditionType.Harvest;
        }
        public double Quantity { get; set; } = 0;
        public Guid ProductionId { get; set; }
        public ProductionDetail Production { get; set; }

    }
}
