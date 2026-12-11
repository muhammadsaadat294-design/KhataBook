
using KhataBook.Models;
using KhataBook.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace KhataBook.Services.Implementations
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<AdminUser> _passwordHasher;

        public PasswordService()
        {
            _passwordHasher = new PasswordHasher<AdminUser>();
        }

        // Generate secure password hash
        public string HashPassword(string password)
        {
            var admin = new AdminUser();

            return _passwordHasher.HashPassword(admin, password);
        }

        // Verify entered password
        public bool VerifyPassword(string password, string passwordHash)
        {
            var admin = new AdminUser();

            var result = _passwordHasher.VerifyHashedPassword(
                admin,
                passwordHash,
                password
            );

            return result != PasswordVerificationResult.Failed;
        }
    }
}
