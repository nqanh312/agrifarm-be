using System.ComponentModel.DataAnnotations;

namespace Service.Identity.DTOs.Auth
{
    public class VerifyTokenRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Token { get; set; }
    }
}
