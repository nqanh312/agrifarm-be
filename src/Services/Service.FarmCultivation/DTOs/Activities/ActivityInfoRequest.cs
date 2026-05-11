using Newtonsoft.Json;
using SharedDomain.Entities.Schedules;
using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Activities
{
    public class ActivityInfoRequest
    {
        [Required]
        public string Title { get; set; }
        [MaxLength(5)]
        [JsonProperty("descriptions")]
        public List<NoteItem> Notes { get; set; } = new();
        [MaxLength(2)]
        public DateTime[] Duration { get; set; } = Array.Empty<DateTime>();
    }
}
