using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Activities.Locations
{
    public class LocationRequest
    {
        [Required]
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
