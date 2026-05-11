using System.ComponentModel.DataAnnotations;

namespace Service.Identity.DTOs.Auth
{
    public class ChangePasswordOnResetRequest
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public string Password { get; set; }
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }

    }
}
