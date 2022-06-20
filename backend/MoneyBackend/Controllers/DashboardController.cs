using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Extensions.Dashboard;
using MoneyBackend.Models.Dashboard;
using MoneyBackend.Services.Dashboard;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly DashboardService _dashboardService;

        public DashboardController(
            ILogger<DashboardController> logger,
            DashboardService dashboardService)
        {
            _logger = logger;
            _dashboardService = dashboardService;
        }

        [HttpGet("overview")]
        public async Task<DashboardViewModel> OverviewAsync()
        {
            return (await _dashboardService.DashboardModelAsync()).AsDashboardViewModel();
        }
    }
}
