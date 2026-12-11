
using System.ComponentModel.DataAnnotations;

namespace KhataBook.Models
{
    public class KhataTransaction
    {
        public int TransactionId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public decimal GivenAmount { get; set; }

        public decimal ReceivedAmount { get; set; }

        public DateTime TransactionDate { get; set; }
        public Customer Customer { get; set; } = null!;
    }
}
 