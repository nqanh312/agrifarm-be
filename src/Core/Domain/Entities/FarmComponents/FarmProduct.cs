using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDomain.Entities.FarmComponents
{
    public class FarmProduct: BaseComponent
    {
        public FarmProduct()
        {
            Unit = "kg";
            IsConsumable = true;
        }
        public Guid FromSeedId { get; set; }
        public FarmSeed FromSeed { get; set; }
        public double? Quantity { get; set; } = 0;
        public string? ProductTypes { get; set; }
    }
}
