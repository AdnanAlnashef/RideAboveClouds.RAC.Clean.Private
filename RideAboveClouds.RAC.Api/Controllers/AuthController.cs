using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCashPoint;
using RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCompany;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authenticationService;
        private readonly IMediator _mediator;

        public AuthController(IAuthService authenticationService, IMediator mediator)
        {
            _authenticationService = authenticationService;
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] AuthRequest request)
        {
            return Ok(await _authenticationService.Login(request));
        }

        [HttpPost("register/company")]
        public async Task<ActionResult<RegistrationResponse>> Register([FromBody] CompanyRegistrationRequest request)
        {
            var response = await _mediator.Send(new RegisterCompanyCommand());
            return Ok(response);
        }

        [HttpPost("register/paymentpoint")]
        public async Task<ActionResult<RegistrationResponse>> Regiser([FromBody] PaymentPointRegistrationRequest request)
        {
            return Ok(await _mediator.Send(new RegisterPaymentPointCommand()));
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegistrationResponse>> Register([FromBody] RegistrationRequset request)
        {
            return Ok(await _authenticationService.Register(request));
        }
    }
}
