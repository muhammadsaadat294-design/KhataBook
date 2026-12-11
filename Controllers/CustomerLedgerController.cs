
using KhataBook.Services.Interfaces;
using KhataBook.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace KhataBook.Controllers
{
    [Authorize]
    public class CustomerLedgerController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly ITransactionService _transactionService;

        public CustomerLedgerController(
            ICustomerService customerService,
            ITransactionService transactionService)
        {
            _customerService = customerService;
            _transactionService = transactionService;
        }

        public async Task<IActionResult> Index(int customerId)
        {
            // Get customer information
            var customer = await _customerService.GetByIdAsync(customerId);

            if (customer == null)
                return NotFound();

            // Get transaction history
            var transactions =
                await _transactionService.GetCustomerTransactionsAsync(customerId);

            // Calculate financial totals
            var totalGiven =
                await _transactionService.GetTotalGivenAsync(customerId);

            var totalReceived =
                await _transactionService.GetTotalReceivedAsync(customerId);

            var balance = totalGiven - totalReceived;

            // Prepare ViewModel
            var viewModel = new CustomerLedgerViewModel
            {
                Customer = customer,
                Transactions = transactions,
                TotalGiven = totalGiven,
                TotalReceived = totalReceived,
                Balance = balance
            };

            return View(viewModel);
        }
    }
}

