using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Additions
{
    public class HarvestActionCreateRequest
    {
        /*[Required]
        public Guid ActvitiyId { get; set; }*/
        [Required]
        public Guid LandId { get; set; }

    }
}
