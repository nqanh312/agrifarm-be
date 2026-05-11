using Newtonsoft.Json;

namespace Service.FarmCultivation.DTOs.Experts
{
    public class ExpertResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
    }
}
