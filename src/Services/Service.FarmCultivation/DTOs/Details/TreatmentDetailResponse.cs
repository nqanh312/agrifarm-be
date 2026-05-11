using Newtonsoft.Json;
using SharedDomain.Entities.FarmComponents;
using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Details
{
    public class TreatmentDetailResponse
    {
        public Guid Id { get; set; }
        /*[JsonProperty("item")]
        public ComponentResponse Component { get; set; }*/
        public string Target { get; set; }
        public string Method { get; set; }
        public bool IsWasteProcess { get; set; } = false;

    }
}
