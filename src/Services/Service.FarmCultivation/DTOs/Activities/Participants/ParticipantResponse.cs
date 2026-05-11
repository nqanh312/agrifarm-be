using Newtonsoft.Json;

namespace Service.FarmCultivation.DTOs.Activities.Participants
{
    public class ParticipantResponse
    {
        public Guid Id { get; set; }
        [JsonProperty("name")]
        public string FullName { get; set; }
        public string Role {  get; set; }
        public bool? IsActive { get; set; } = null;
    }
}
