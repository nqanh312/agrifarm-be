using Newtonsoft.Json;
using SharedDomain.Defaults;

namespace Service.Identity.DTOs.Certificates
{
    public class CertificateRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Provider { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
    }
}
