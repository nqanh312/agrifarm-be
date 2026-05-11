using Newtonsoft.Json;

namespace Service.Supply.DTOs
{
    public class SupplyItemResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
    }
}
