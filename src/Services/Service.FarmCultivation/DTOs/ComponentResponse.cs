using Newtonsoft.Json;

namespace Service.FarmCultivation.DTOs
{
    public class ComponentResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        [JsonProperty("img")]
        public string? Resource { get; set; }
    }
}
