using Newtonsoft.Json;
using SharedDomain.Entities.Schedules;
using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Experts
{
    public class ExpertRequest
    {
        [Required]

        [StringLength(100)]
        public string FullName { get; set; }
        [StringLength(3000)]
        public string? Description { get; set; }
        [Required]
        [StringLength(100)]
        public string ExpertField { get; set; }
        [JsonProperty("url")]
        public string? Resource { get; set; }
        [MaxLength(10)]
        public List<NoteItem>? ExternalProfiles { get; set; }

    }
}
