using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDomain.Entities.FarmComponents
{
    public class FarmEquipment: BaseComponent
    {
        public FarmEquipment() {
            Unit = "item";
        }
        public decimal? UnitPrice { get; set; } = 0;
        public double? Stock { get; set; } = 0;
        public double? InUse { get; set; } = 0;

        public DateTime? ExpiredIn { get; set; }
    }
}
