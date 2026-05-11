using SharedDomain.Defaults;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Service.Supply.DTOs
{
    public class StaticCostRequest
    {
        public DateTime Start { get; set; } = DateTime.ParseExact("2020-01-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        public DateTime End { get; set; } = DateTime.ParseExact("2021-01-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        public Period? ViewBy { get; set; } = Period.Year;

    }

    
}
