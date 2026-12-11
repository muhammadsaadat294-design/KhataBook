using KhataBook.Models;
using KhataBook.Data;
using KhataBook.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KhataBook.Services.Implementations
{
    public class CustomerService:ICustomerService
    {
        private readonly ApplicationDbContext _context;
        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        }
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerId == id);
        }
        public async Task<bool> CreateAsync(Customer customer)
        {
            if(string.IsNullOrWhiteSpace(customer.Name) || string.IsNullOrWhiteSpace(customer.MobileNumber))
            {
                return false; 
            }
            customer.Name = customer.Name.Trim();
            customer.MobileNumber = customer.MobileNumber.Trim();
            customer.Address = customer.Address?.Trim();
            await _context.Customers.AddAsync(customer);
             await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(Customer customer)
        {
            var existingCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);
            if (existingCustomer == null)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(customer.Name) || string.IsNullOrWhiteSpace(customer.MobileNumber))
            {
                return false;
            }
            existingCustomer.Name = customer.Name.Trim();
            existingCustomer.MobileNumber = customer.MobileNumber.Trim();
            existingCustomer.Address = customer.Address?.Trim();
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _context.Customers
                 .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
            {
                return false;
            }
            bool hasTransactions = await _context.Transactions
                .AnyAsync(t => t.CustomerId == id);

            if (hasTransactions)
            {
                return false;
            }

            _context.Customers.Remove(customer);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Customer>> SearchAsync(string? searchTerm)
        {
            var query = _context.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(c =>
                    c.Name.Contains(searchTerm) ||
                    c.MobileNumber.Contains(searchTerm)
                );
            }

            return await query
                .OrderBy(c => c.Name)
                .ToListAsync();
        }


    }
}
