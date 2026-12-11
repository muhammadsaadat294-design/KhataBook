
using System.ComponentModel.DataAnnotations;

namespace KhataBook.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required")]
        [StringLength(20)]
        public string MobileNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        public ICollection<KhataTransaction> Transactions { get; set; }
            = new List<KhataTransaction>();
    }
}
