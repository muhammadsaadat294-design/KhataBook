
using KhataBook.Services.Interfaces;
using KhataBook.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace KhataBook.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();

            model.TotalCustomers =
                await _dashboardService.GetTotalCustomersAsync();

            model.TotalGiven =
                await _dashboardService.GetTotalGivenAsync();

            model.TotalReceived =
                await _dashboardService.GetTotalReceivedAsync();

            model.OutstandingBalance =
                await _dashboardService.GetOutstandingBalanceAsync();

            return View(model);
        }
    }
}
