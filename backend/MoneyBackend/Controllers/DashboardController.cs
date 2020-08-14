using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoneyBackend.Models.Dashboard;
using MoneyBackend.Services.Dashboard;
using MoneyBackend.Services.Models.Dashboard;

namespace MoneyBackend.Controllers
{
    [ApiController]
    [Route("dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly DashboardService _dashboardService;
        private readonly IMapper _mapper;

        public DashboardController(
            ILogger<DashboardController> logger,
            DashboardService dashboardService,
            IMapper mapper)
        {
            _logger = logger;
            _dashboardService = dashboardService;
            _mapper = mapper;
        }

        [HttpGet("overview")]
        public async Task<DashboardViewModel> OverviewAsync()
        {
            return _mapper.Map<DashboardModel, DashboardViewModel>(await _dashboardService.DashboardModelAsync());
        }
    }
}
