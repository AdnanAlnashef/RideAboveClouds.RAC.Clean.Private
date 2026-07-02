using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Application.Models.Identity.Enums;
using RideAboveClouds.RAC.Identity.Models;

namespace RideAboveClouds.RAC.Identity.Services
{
    public class AuthService : IAuthServiceIdentity
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManger;
        private readonly JwtSettings _jwtSettings;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManger,
            IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _signInManger = signInManger;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<AuthResponse> Login(AuthRequest authRequest)
        {
            var user = await _userManager.FindByEmailAsync(authRequest.Email);
            if (user is null)
                throw new NotFoundException($"User with {authRequest.Email} Not Found", authRequest.Email);

            var result = await _signInManger.CheckPasswordSignInAsync(user, authRequest.Password, false);
            if (result.Succeeded == false)
                throw new BadRequestException($"Credentials for {authRequest.Email} arn't Valid.");

            JwtSecurityToken jwtSecurityToken = await GenrateToken(user);

            var response = new AuthResponse
            {
                Id = user.Id,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                UserName = user.UserName,
                Email = user.Email
            };
            return response;
        }

        public async Task<RegistrationResponse> Register(RegistrationRequset registrationRequset)
        {
            var user = new ApplicationUser
            {
                Email = registrationRequset.Email,
                FirstName = registrationRequset.FirstName,
                LastName = registrationRequset.LastName,
                UserName = registrationRequset.UserName,
                Banned = false,
                DisplayName = registrationRequset.DisplayName,
                NationalId = registrationRequset.NationalId,
                GovernorateId = registrationRequset.GovernorateId,
                PhoneNumber = registrationRequset.PhoneNumber
            };

            if (registrationRequset.PhotoFile is not null && registrationRequset.PhotoFile.Length > 0)
            {
                user.PhotoUrl = Convert.ToBase64String(registrationRequset.PhotoFile);
            }
            else if (!string.IsNullOrEmpty(registrationRequset.PhotoUrl))
            {
                user.PhotoUrl = registrationRequset.PhotoUrl;
            }

            user.IsActive = registrationRequset.RegistrationType == RegistrationType.Rider ? true : false;

            var result = await _userManager.CreateAsync(user, registrationRequset.Password);

            if (result.Succeeded)
            {
                switch(registrationRequset.RegistrationType)
                {
                    case RegistrationType.Rider:
                        await _userManager.AddToRoleAsync(user, "Rider");
                        break;
                    case RegistrationType.Supervisor:
                        await _userManager.AddToRoleAsync(user, "Supervisor");
                        break;
                }
                return new RegistrationResponse() { UserId = user.Id };
            }
            else
            {
                StringBuilder str = new StringBuilder();
                foreach (var error in result.Errors)
                    str.AppendFormat(".{0}\n", error.Description);
                throw new BadRequestException($"{str}");
            }
        }

        public async Task<RegistrationResponse> Register(CompanyRegistrationRequest companyRegistrationRequest)
        {
            var user = new ApplicationUser
            {
                Email = companyRegistrationRequest.Email,
                FirstName = companyRegistrationRequest.FirstName,
                LastName = companyRegistrationRequest.LastName,
                UserName = companyRegistrationRequest.UserName,
                IsActive = false,
                Banned = false,
                DisplayName = companyRegistrationRequest.DisplayName,
                NationalId = companyRegistrationRequest.NationalId,
                GovernorateId = companyRegistrationRequest.GovernorateId,
                PhoneNumber = companyRegistrationRequest.PhoneNumber
            };

            if (companyRegistrationRequest.PhotoFile is not null && companyRegistrationRequest.PhotoFile.Length > 0)
            {
                user.PhotoUrl = Convert.ToBase64String(companyRegistrationRequest.PhotoFile);
            }
            else if (!string.IsNullOrEmpty(companyRegistrationRequest.PhotoUrl))
            {
                user.PhotoUrl = companyRegistrationRequest.PhotoUrl;
            }

            var result = await _userManager.CreateAsync(user, companyRegistrationRequest.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Company");

                return new RegistrationResponse() { UserId = user.Id };
            }
            else
            {
                StringBuilder str = new StringBuilder();
                foreach (var error in result.Errors)
                    str.AppendFormat(".{0}\n", error.Description);
                throw new BadRequestException($"{str}");
            }
        }

        public async Task<RegistrationResponse> Register(PaymentPointRegistrationRequest paymentRegistrationRequest)
        {
            var user = new ApplicationUser
            {
                Email = paymentRegistrationRequest.Email,
                FirstName = paymentRegistrationRequest.FirstName,
                LastName = paymentRegistrationRequest.LastName,
                UserName = paymentRegistrationRequest.UserName,
                IsActive = false,
                Banned = false,
                DisplayName = paymentRegistrationRequest.DisplayName,
                NationalId = paymentRegistrationRequest.NationalId,
                GovernorateId = paymentRegistrationRequest.GovernorateId,
                PhoneNumber = paymentRegistrationRequest.PhoneNumber
            };

            if (paymentRegistrationRequest.PhotoFile is not null && paymentRegistrationRequest.PhotoFile.Length > 0)
            {
                user.PhotoUrl = Convert.ToBase64String(paymentRegistrationRequest.PhotoFile);
            }
            else if (!string.IsNullOrEmpty(paymentRegistrationRequest.PhotoUrl))
            {
                user.PhotoUrl = paymentRegistrationRequest.PhotoUrl;
            }

            var result = await _userManager.CreateAsync(user, paymentRegistrationRequest.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "PaymentPoint");

                return new RegistrationResponse() { UserId = user.Id };
            }
            else
            {
                StringBuilder str = new StringBuilder();
                foreach (var error in result.Errors)
                    str.AppendFormat(".{0}\n", error.Description);
                throw new BadRequestException($"{str}");
            }
        }

        private async Task<JwtSecurityToken> GenrateToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = roles.Select(q => new Claim(ClaimTypes.Role, q)).ToList();

            var Claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: Claims,
                expires: DateTime.Now.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: signingCredentials
            );

            return jwtSecurityToken;
        }
    }
}
