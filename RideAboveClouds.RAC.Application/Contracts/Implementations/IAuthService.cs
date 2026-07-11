using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IAuthService
    {
        Task<AuthResponse> Login(AuthRequest authRequest);
        Task<RegistrationResponse> Register(RegistrationRequset registrationRequset);
        Task<RegistrationResponse> Register(CompanyRegistrationRequest companyRegistrationRequest);
        Task<RegistrationResponse> Register(PaymentPointRegistrationRequest paymentRegistrationRequest);
    }
}
