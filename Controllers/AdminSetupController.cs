
using KhataBook.Data;
using KhataBook.Models;
using KhataBook.Services.Interfaces;
using KhataBook.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhataBook.Controllers
{
    public class AdminSetupController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IWebHostEnvironment _environment;

        public AdminSetupController(
            ApplicationDbContext context,
            IPasswordService passwordService,
            IWebHostEnvironment environment)
        {
            _context = context;
            _passwordService = passwordService;
            _environment = environment;
        }

        // GET: AdminSetup/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            if (await _context.AdminUsers.AnyAsync())
            {
                return BadRequest("Admin account already exists.");
            }

            return View();
        }

        // POST: AdminSetup/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminSetupViewModel model)
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            if (await _context.AdminUsers.AnyAsync())
            {
                return BadRequest("Admin account already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var username = model.Username.Trim();

            if (await _context.AdminUsers.AnyAsync(
                a => a.Username == username))
            {
                ModelState.AddModelError(
                    "Username",
                    "This username is already taken.");

                return View(model);
            }

            var admin = new AdminUser
            {
                Username = username,
                PasswordHash = _passwordService.HashPassword(model.Password)
            };

            _context.AdminUsers.Add(admin);

            await _context.SaveChangesAsync();

            return Content(
                "Admin account created successfully. Remove or disable AdminSetupController before deployment."
            );
        }
    }
}
