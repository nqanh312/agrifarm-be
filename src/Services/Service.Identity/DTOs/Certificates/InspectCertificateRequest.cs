using Newtonsoft.Json;
using SharedDomain.Defaults;
using System.ComponentModel.DataAnnotations;

namespace Service.Identity.DTOs.Certificates
{
    public class InspectCertificateRequest
    {
        [Required]
        public bool Decision { get; set; }
        [MaxLength(3000)]
        public string Notes { get; set; }
    }
}
