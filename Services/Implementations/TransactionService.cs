
using KhataBook.Data;
using KhataBook.Models;
using KhataBook.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KhataBook.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;

        public TransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<KhataTransaction>> GetCustomerTransactionsAsync(
            int customerId)
        {
            return await _context.Transactions
                .Where(t => t.CustomerId == customerId)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.TransactionId)
                .ToListAsync();
        }

        public async Task<decimal> GetCustomerBalanceAsync(int customerId)
        {
            var totalGiven = await GetTotalGivenAsync(customerId);

            var totalReceived = await GetTotalReceivedAsync(customerId);

            return totalGiven - totalReceived;
        }

        public async Task<decimal> GetTotalGivenAsync(int customerId)
        {
            return await _context.Transactions
                .Where(t => t.CustomerId == customerId)
                .SumAsync(t => (decimal?)t.GivenAmount) ?? 0;
        }

        public async Task<decimal> GetTotalReceivedAsync(int customerId)
        {
            return await _context.Transactions
                .Where(t => t.CustomerId == customerId)
                .SumAsync(t => (decimal?)t.ReceivedAmount) ?? 0;
        }
        public async Task<bool> CreateAsync(KhataTransaction transaction)
        {
            // 1. Check customer ID
            if (transaction.CustomerId <= 0)
            {
                return false;
            }

            // 2. Check whether customer exists
            bool customerExists = await _context.Customers
                .AnyAsync(c => c.CustomerId == transaction.CustomerId);

            if (!customerExists)
            {
                return false;
            }

            // 3. Check that amounts are not negative
            if (transaction.GivenAmount < 0 ||
                transaction.ReceivedAmount < 0)
            {
                return false;
            }

            // 4. Exactly one amount must be greater than zero
            bool validGiven =
                transaction.GivenAmount > 0 &&
                transaction.ReceivedAmount == 0;

            bool validReceived =
                transaction.ReceivedAmount > 0 &&
                transaction.GivenAmount == 0;

            if (!validGiven && !validReceived)
            {
                return false;
            }

            // 5. Save transaction
            await _context.Transactions.AddAsync(transaction);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int transactionId)
        {
            // 1. Find transaction by ID
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

            // 2. Check whether transaction exists
            if (transaction == null)
            {
                return false;
            }

            // 3. Remove transaction
            _context.Transactions.Remove(transaction);

            // 4. Save changes in database
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<KhataTransaction?> GetByIdAsync(int transactionId)
        {
            return await _context.Transactions
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);
        }
    }
}
