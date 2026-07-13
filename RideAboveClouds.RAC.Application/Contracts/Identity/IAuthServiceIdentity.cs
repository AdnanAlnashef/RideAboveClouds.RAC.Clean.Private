using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Contracts.Identity
{
    public interface IAuthServiceIdentity
    {
        Task<AuthResponse> Login(AuthRequest authRequest);
        Task<RegistrationResponse> Register(RegistrationRequset registrationRequset);
        Task<RegistrationResponse> Register(CompanyRegistrationRequest companyRegistrationRequest);
        Task<RegistrationResponse> Register(PaymentPointRegistrationRequest paymentRegistrationRequest);
    }
}
