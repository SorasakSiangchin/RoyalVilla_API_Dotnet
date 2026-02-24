using System.ComponentModel.DataAnnotations;

namespace RoyalVilla.DTO
{
    public class LoginRequestDTO
    {
        [EmailAddress]
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
