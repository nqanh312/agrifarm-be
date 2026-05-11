using Newtonsoft.Json;

namespace Service.FarmCultivation.DTOs.Activities.Materials
{
    public class MaterialResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        [JsonProperty("img")]
        public string? Resource { get; set; }
        public double UseVal { get; set; }
        public string Unit {  get; set; }
    }
}
