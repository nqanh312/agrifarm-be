using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Service.FarmCultivation.DTOs.Activities.Materials;
using Service.FarmCultivation.DTOs.Activities.Participants;
using Service.FarmCultivation.DTOs.Seasons;
using SharedDomain.Entities.Schedules;

namespace Service.FarmCultivation.DTOs.Activities
{
    public class ActivityResponse
    {
        public Guid Id { get; set; }
        public SeasonResponse Season { get; set; }
        public LandVM Location { get; set; }
        public string Tag { get; set; }
        public string Title { get; set; }
        [JsonProperty("descriptions")]
        public List<NoteItem> Notes { get; set; }
        [JsonProperty("participants")]
        public List<ParticipantResponse> ParticipantsRes { get; set; }
        public List<MaterialResponse> Materials { get; set; }

        //public List<UserResponse> Workers { get; set; } = new();
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        [JsonProperty("start")]
        public DateTime? StartIn { get; set; }
        [JsonProperty("end")]
        public DateTime? EndIn { get; set; }
        public bool EditAble { get; set; }
        public bool IsWaiting {  get; set; }
        public bool Completable {  get; set; } =false;
        public AdditionResponse Addition { get; set; }
    }
}
