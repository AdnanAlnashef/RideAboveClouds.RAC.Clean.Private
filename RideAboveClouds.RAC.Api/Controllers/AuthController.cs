using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] AuthRequest request)
        {
            return Ok(await _authService.Login(request));
        }

        [CheckAccountStatus]
        [HttpPost("register/company")]
        [ProducesResponseType(201)]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RegistrationResponse>> Register([FromBody] CompanyRegistrationRequest request)
        {
            var response = await _authService.Register(request);
            return Ok(response);
        }

        [CheckAccountStatus]
        [HttpPost("register/paymentpoint")]
        [ProducesResponseType(201)]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RegistrationResponse>> Regiser([FromBody] PaymentPointRegistrationRequest request)
        {
            return Ok(await _authService.Register(request));
        }

        [CheckAccountStatus]
        [HttpPost("register")]
        [ProducesResponseType(201)]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RegistrationResponse>> Register([FromBody] RegistrationRequset request)
        {
            return Ok(await _authService.Register(request));
        }
    }
}
