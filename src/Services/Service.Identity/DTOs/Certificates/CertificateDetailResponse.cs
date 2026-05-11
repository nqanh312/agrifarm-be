using Newtonsoft.Json;
using Service.Identity.DTOs.User;
using SharedDomain.Defaults;
using System.ComponentModel.DataAnnotations;

namespace Service.Identity.DTOs.Certificates
{
    public class CertificateDetailResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Provider { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
        public DecisonOption Decison { get; set; }
        public DateTime? DecisionDate { get; set; } = null;
        [MaxLength(int.MaxValue)]
        public string? InspectorNotes { get; set; } = null;
        public UserMinResponse? Inspector { get; set; }
    }
}
