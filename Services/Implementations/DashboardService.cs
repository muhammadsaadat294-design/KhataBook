
using KhataBook.Data;
using KhataBook.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KhataBook.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get total customers
        public async Task<int> GetTotalCustomersAsync()
        {
            return await _context.Customers.CountAsync();
        }

        // Get total amount given to customers
        public async Task<decimal> GetTotalGivenAsync()
        {
            return await _context.Transactions
                .SumAsync(t => (decimal?)t.GivenAmount) ?? 0;
        }

        // Get total amount received from customers
        public async Task<decimal> GetTotalReceivedAsync()
        {
            return await _context.Transactions
                .SumAsync(t => (decimal?)t.ReceivedAmount) ?? 0;
        }

        // Calculate outstanding balance
        public async Task<decimal> GetOutstandingBalanceAsync()
        {
            var totalGiven = await GetTotalGivenAsync();

            var totalReceived = await GetTotalReceivedAsync();

            return totalGiven - totalReceived;
        }
    }
}
