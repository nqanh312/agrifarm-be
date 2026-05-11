using SharedDomain.Entities.FarmComponents.Common;
using SharedDomain.Entities.FarmComponents;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Service.Water.DTOs
{
    public class WaterRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }

        [MaxLength(10), MinLength(1)]
        [JsonProperty("url")]
        public string? Resource { get; set; }
        public List<PropertyValue>? Properties { get; set; }

        public List<PositionPoint>? Positions { get; set; }
    }
}
