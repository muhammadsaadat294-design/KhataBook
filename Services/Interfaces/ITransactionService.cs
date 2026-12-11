using KhataBook.Models;

namespace KhataBook.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<List<KhataTransaction>> GetCustomerTransactionsAsync(int customerId);

        Task<decimal> GetCustomerBalanceAsync(int customerId);

        Task<decimal> GetTotalGivenAsync(int customerId);

        Task<decimal> GetTotalReceivedAsync(int customerId);

        // New method: save a transaction
        Task<bool> CreateAsync(KhataTransaction transaction);
        Task<bool> DeleteAsync(int transactionId);
        Task<KhataTransaction?> GetByIdAsync(int transactionId);
    }
}