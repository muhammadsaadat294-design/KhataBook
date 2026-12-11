
using KhataBook.Models;

namespace KhataBook.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync();

        Task<Customer?> GetByIdAsync(int id);

        Task<bool> CreateAsync(Customer customer);

        Task<bool> UpdateAsync(Customer customer);

        Task<bool> DeleteAsync(int id);

        Task<List<Customer>> SearchAsync(string? searchTerm);
    }
}
