
using KhataBook.Models;

namespace KhataBook.ViewModels
{
    public class CustomerLedgerViewModel
    {
        public Customer Customer { get; set; } = null!;

        public List<KhataTransaction> Transactions { get; set; }
            = new List<KhataTransaction>();

        public decimal TotalGiven { get; set; }

        public decimal TotalReceived { get; set; }

        public decimal Balance { get; set; }
    }
}
