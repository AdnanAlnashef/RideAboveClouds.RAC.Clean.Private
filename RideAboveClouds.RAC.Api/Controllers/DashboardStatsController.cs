using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.DashboardDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardStatsController : ControllerBase
    {
        private readonly IDashboardStatsService _dashboardStatsService;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IUserRepository _userRepository;

        public DashboardStatsController(IDashboardStatsService dashboardStatsService,
            IUserServiceIdentity userServiceIdentity, IUserRepository userRepository)
        {
            _dashboardStatsService = dashboardStatsService;
            _userServiceIdentity = userServiceIdentity;
            _userRepository = userRepository;
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpGet("admin")]
        [ProducesResponseType(typeof(AdminDashboardStatsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<AdminDashboardStatsDto>> GetAdminStats()
        {
            return Ok(await _dashboardStatsService.GetAdminStatsAsync());
        }

        [Authorize(Roles = "Supervisor,Administrator,SuperAdmin")]
        [HttpGet("supervisor/{applicationUserId}")]
        [ProducesResponseType(typeof(SupervisorDashboardStatsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SupervisorDashboardStatsDto>> GetSupervisorStats([FromRoute] string applicationUserId)
        {
            var user = await _userRepository.GetUserByApplicationUserIdAsync(applicationUserId);
            if (user is null)
                return NotFound();

            return Ok(await _dashboardStatsService.GetSupervisorStatsAsync(user.Id));
        }

        [Authorize(Roles = "PaymentPoint,Administrator,SuperAdmin")]
        [HttpGet("payment-point/{applicationUserId}")]
        [ProducesResponseType(typeof(PaymentPointDashboardStatsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PaymentPointDashboardStatsDto>> GetPaymentPointStats([FromRoute] string applicationUserId)
        {
            var user = await _userRepository.GetUserByApplicationUserIdAsync(applicationUserId);
            if (user is null)
                return NotFound();

            return Ok(await _dashboardStatsService.GetPaymentPointStatsAsync(user.Id));
        }

        [Authorize(Roles = "Company,Administrator,SuperAdmin")]
        [HttpGet("company/{applicationUserId}")]
        [ProducesResponseType(typeof(CompanyDashboardStatsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<CompanyDashboardStatsDto>> GetCompanyStats([FromRoute] string applicationUserId)
        {
            var user = await _userRepository.GetUserByApplicationUserIdAsync(applicationUserId);
            if (user is null)
                return NotFound();

            return Ok(await _dashboardStatsService.GetCompanyStatsAsync(user.Id));
        }
    }
}
