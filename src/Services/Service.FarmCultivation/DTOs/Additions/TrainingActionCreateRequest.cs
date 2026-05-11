using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Additions
{
    public class TrainingActionCreateRequest
    {
        [Required]
        public Guid ExpertId { get; set; }
        [StringLength(3000)]
        public string Description { get; set; }
        [MaxLength(10)]
        public List<string> Contents { get; set; } = new();
    }
}
