using System.ComponentModel.DataAnnotations;

namespace Service.Identity.DTOs.Auth
{
    public class ResetPassRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
