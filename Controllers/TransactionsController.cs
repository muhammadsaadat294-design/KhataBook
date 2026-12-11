using KhataBook.Models;
using KhataBook.Services.Interfaces;
using KhataBook.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace KhataBook.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly ICustomerService _customerService;

        public TransactionsController(
            ITransactionService transactionService,
            ICustomerService customerService)
        {
            _transactionService = transactionService;
            _customerService = customerService;
        }

        // Display transaction form
        [HttpGet]
        public async Task<IActionResult> Create(int customerId)
        {
            var customer = await _customerService.GetByIdAsync(customerId);

            if (customer == null)
            {
                return NotFound();
            }

            var model = new CreateTransactionViewModel
            {
                CustomerId = customerId,
                TransactionDate = DateTime.Now
            };

            await LoadCustomersAsync(customerId);

            return View(model);
        }

        // Receive and save transaction form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateTransactionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCustomersAsync(model.CustomerId);
                return View(model);
            }

            var transaction = new KhataTransaction
            {
                CustomerId = model.CustomerId,
                TransactionDate = model.TransactionDate
            };

            if (model.TransactionType == "Given")
            {
                transaction.GivenAmount = model.Amount;
                transaction.ReceivedAmount = 0;
            }
            else if (model.TransactionType == "Received")
            {
                transaction.GivenAmount = 0;
                transaction.ReceivedAmount = model.Amount;
            }
            else
            {
                ModelState.AddModelError(
                    "TransactionType",
                    "Please select a valid transaction type.");

                await LoadCustomersAsync(model.CustomerId);
                return View(model);
            }

            bool result = await _transactionService.CreateAsync(transaction);

            if (!result)
            {
                ModelState.AddModelError(
                    "",
                    "Transaction could not be saved. Please check your information.");

                await LoadCustomersAsync(model.CustomerId);
                return View(model);
            }

            TempData["SuccessMessage"] = "Transaction added successfully!";

            return RedirectToAction(
                "Index",
                "CustomerLedger",
                new { customerId = model.CustomerId });
        }

        // Load customers for dropdown
        private async Task LoadCustomersAsync(int selectedCustomerId)
        {
            var customers = await _customerService.GetAllAsync();

            ViewBag.Customers = new SelectList(
                customers,
                "CustomerId",
                "Name",
                selectedCustomerId
            );
        }
        // Display delete confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _transactionService.GetByIdAsync(id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // Delete transaction after confirmation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transaction = await _transactionService.GetByIdAsync(id);

            if (transaction == null)
            {
                return NotFound();
            }

            int customerId = transaction.CustomerId;

            bool result = await _transactionService.DeleteAsync(id);

            if (!result)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Transaction deleted successfully!";

            return RedirectToAction(
                "Index",
                "CustomerLedger",
                new { customerId = customerId });
        }
    }
}