using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Additions
{
    public class TreatmentActionCreateRequest
    {
        [Required]
        // public Guid ItemId { get; set; }
        public string Target { get; set; }
        [StringLength(3000)]
        public string Method { get; set; }
        public bool IsWaste { get; set; } = false;
    }
}
