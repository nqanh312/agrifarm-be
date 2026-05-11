using SharedDomain.Defaults;
using System.Globalization;

namespace Service.Identity.DTOs.User
{
    public class StaticStaffRequest
    {
        public DateTime Start { get; set; } = DateTime.ParseExact("2020-01-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        public DateTime End { get; set; } = DateTime.ParseExact("2021-01-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        public Period? ViewBy { get; set; } = Period.Year;
    }
}
