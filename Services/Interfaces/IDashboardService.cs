
namespace KhataBook.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<int> GetTotalCustomersAsync();

        Task<decimal> GetTotalGivenAsync();

        Task<decimal> GetTotalReceivedAsync();

        Task<decimal> GetOutstandingBalanceAsync();
    }
}
