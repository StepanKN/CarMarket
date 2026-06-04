using System.ComponentModel.DataAnnotations;

namespace CarMarket.Domains.Models.User
{
    public class UserAuthDto
    {
        [Required]
        public string Login { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
