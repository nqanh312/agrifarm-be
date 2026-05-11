using Newtonsoft.Json;

namespace Service.FarmCultivation.DTOs.FarmProducts
{
    public class FarmProductResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Quantity { get; set; }
        public string Unit {  get; set; }
        [JsonProperty("seedRef")]
        public SeedVM FromSeed { get; set; }
        [JsonProperty("img")]
        public string? Resource { get; set; }
    }
}
