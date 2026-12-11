
using KhataBook.Models;
using KhataBook.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace KhataBook.Controllers
{
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;
        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(string? searchTerm)
        {
            List<Customer> customers;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                customers = await _customerService.GetAllAsync();
            }
            else
            {
                customers = await _customerService.SearchAsync(searchTerm);
            }

            // Show latest customer first
            customers = customers
                .OrderByDescending(c => c.CustomerId)
                .ToList();

            ViewData["SearchTerm"] = searchTerm;

            return View(customers);
        }


        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            bool result = await _customerService.CreateAsync(customer);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create customer. Please check the information."
                );

                return View(customer);
            }

            TempData["Success"] = "Customer created successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            bool result = await _customerService.UpdateAsync(customer);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update customer."
                );

                return View(customer);
            }

            TempData["Success"] = "Customer updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool result = await _customerService.DeleteAsync(id);

            if (!result)
            {
                TempData["Error"] =
                    "Customer could not be deleted. Customer may have transaction history.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Customer deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
