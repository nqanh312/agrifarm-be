using System.ComponentModel.DataAnnotations;

namespace Service.Identity.DTOs.User
{
    public class ChangePasswordRequest
    {
        
        [Required]
        public string OldPassword { get; set; }
        [Required]
        public string NewPassword { get; set; }
        [Required]
        [Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set;}
    }
}
