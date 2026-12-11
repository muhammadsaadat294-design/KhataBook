
using System.ComponentModel.DataAnnotations;

namespace KhataBook.ViewModels
{
    public class CreateTransactionViewModel
    {
        [Required]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Transaction type is required")]
        public string TransactionType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, 9999999999999999.99,
            ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }
            = DateTime.Now;
    }
}

