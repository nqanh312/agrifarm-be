using Newtonsoft.Json;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.FarmComponents.Common;

namespace Service.Soil.DTOs
{
    public class LandResponse
    {
        public Guid Id { get; set; }
        public Guid SiteId { get; set; }
        public string SiteName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Acreage { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
        public List<PropertyValue> Properties { get; set; }

        public List<PositionPoint> Positions { get; set; }
    }
}
