using Newtonsoft.Json;

namespace Service.Nofitications.DTOs
{
    public class WarningDiseaseRequest
    {
        public Guid? SiteId { get; set; }
        public string? Distance { get; set; }
        public string? DiseaseName { get; set; }
    }
}
