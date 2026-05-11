using Newtonsoft.Json;
using SharedDomain.Entities.Training;

namespace Service.FarmCultivation.DTOs.Experts
{
    public class FullExpertResponse
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? Description { get; set; }
        public string? ExpertField { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
        public List<ExpertCertification> Certificates { get; set; }
    }
}
