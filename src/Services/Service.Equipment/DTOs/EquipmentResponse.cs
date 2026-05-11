using Newtonsoft.Json;

namespace Service.Equipment.DTOs
{
    public class EquipmentResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Stock { get; set; }
        [JsonProperty("measureUnit")]
        public string Unit { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public double? InUse { get; set; }
        public DateTime? ExpiredIn { get; set; }
        public string? Notes { get; set; }
    }
}
