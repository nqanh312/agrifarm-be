using Newtonsoft.Json;

namespace Service.FarmSite.DTOs.Documents
{
    public class DocumentResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        [JsonProperty("url")]
        public string Resource { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
