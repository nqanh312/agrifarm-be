using SharedDomain.Defaults;
using System.ComponentModel.DataAnnotations;

namespace Service.Identity.DTOs.User
{
    public class UpRoleRequest
    {
        [Required]
        public AccountType Role { get; set; }
        public string? Note { get; set; }
    }
}
