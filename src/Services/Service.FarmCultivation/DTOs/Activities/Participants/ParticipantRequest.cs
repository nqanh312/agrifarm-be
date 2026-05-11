using SharedDomain.Defaults;
using System.ComponentModel.DataAnnotations;

namespace Service.FarmCultivation.DTOs.Activities.Participants
{
    public class ParticipantRequest
    {
        [Required]
        public Guid Id { get; set; }
        public string Name { get; set; }

        [Required]
        public ActivityRole Role { get; set; }
        

    }

    
}
