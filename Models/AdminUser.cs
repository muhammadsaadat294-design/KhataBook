
using System.ComponentModel.DataAnnotations;

namespace KhataBook.Models
{
    public class AdminUser
    {
        public int AdminId { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
