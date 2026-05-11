using Newtonsoft.Json;

namespace Service.FarmSite.DTOs.Documents
{
    public class DocumentRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        [JsonProperty("url")]
        public string Resource { get; set; }
    }
}
