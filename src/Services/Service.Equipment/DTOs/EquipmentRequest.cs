using Newtonsoft.Json;

namespace Service.Equipment.DTOs
{
    public class EquipmentRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string? Notes { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
    }
}
