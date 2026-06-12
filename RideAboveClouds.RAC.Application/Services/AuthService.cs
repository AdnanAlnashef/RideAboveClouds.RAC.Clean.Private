using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Application.Validations;
using RideAboveClouds.RAC.Application.Validations.RegistrationValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthServiceIdentity _authServiceIdentity;
        private readonly ISponsoringCompanyRepository _companyRepository;
        private readonly IPaymentPointRepository _paymentPointRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IUserServiceIdentity _userServiceIdentity;

        public AuthService(IAuthServiceIdentity authServiceIdentity, ISponsoringCompanyRepository companyRepository,
            IPaymentPointRepository paymentPointRepository, IUserRepository userRepository, IMapper mapper
            , IUserServiceIdentity userServiceIdentity)
        {
            _authServiceIdentity = authServiceIdentity;
            _companyRepository = companyRepository;
            _paymentPointRepository = paymentPointRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _userServiceIdentity = userServiceIdentity;
        }

        public async Task<AuthResponse> Login(AuthRequest authRequest)
        {
            var response = await _authServiceIdentity.Login(authRequest);

            return response;
        }

        public async Task<RegistrationResponse> Register(RegistrationRequset registrationRequset)
        {
            var registerValidator = new BaseRegistrationRequestValidator(_userServiceIdentity);
            var validateResult = await registerValidator.ValidateAsync(registrationRequset);

            if (validateResult.Errors.Any())
                throw new BadRequestException("Validation failed", validateResult);

            var response = await _authServiceIdentity.Register(registrationRequset);

            var user = new User
            {
                ApplicationUserId = response.UserId,
                ExperianceYears = registrationRequset.ExperianceYears
            };

            await _userRepository.CreateAsync(user);

            return response;
        }

        public async Task<RegistrationResponse> Register(CompanyRegistrationRequest companyRegistrationRequest)
        {
            var registerCompanyValidator1 = new CompanyRegistrationRequestValidator(_companyRepository);
            var registerCompanyValidator2 = new BaseRegistrationRequestValidator(_userServiceIdentity);
            var validateResult1 = await registerCompanyValidator1.ValidateAsync(companyRegistrationRequest);
            var validateResult2 = await registerCompanyValidator2.ValidateAsync(companyRegistrationRequest);

            if (validateResult1.Errors.Any())
                throw new BadRequestException("Validation failed", validateResult1);

            if (validateResult2.Errors.Any())
                throw new BadRequestException("Validation failed", validateResult2);


            var response = await _authServiceIdentity.Register(companyRegistrationRequest);

            var user = new User
            {
                ApplicationUserId = response.UserId,
                ExperianceYears = companyRegistrationRequest.ExperianceYears
            };

            await _userRepository.CreateAsync(user);

            var sponsoringCompany = _mapper.Map<SponsoringCompany>(companyRegistrationRequest);
            sponsoringCompany.CompanyActorId = user.Id;

            await _companyRepository.CreateAsync(sponsoringCompany);

            return response;
        }

        public async Task<RegistrationResponse> Register(PaymentPointRegistrationRequest paymentRegistrationRequest)
        {
            var registerPaymentPointValidator1 = new PaymentPointRegistrationRequestValidator(_paymentPointRepository);
            var registerPaymentPointValidator2 = new BaseRegistrationRequestValidator(_userServiceIdentity);
            var validateResult1 = await registerPaymentPointValidator1.ValidateAsync(paymentRegistrationRequest);
            var validateResult2 = await registerPaymentPointValidator2.ValidateAsync(paymentRegistrationRequest);

            if (validateResult1.Errors.Any())
                throw new BadRequestException("Validation failed", validateResult1);

            if (validateResult2.Errors.Any())
                throw new BadRequestException("Validation failed", validateResult2);

            var response = await _authServiceIdentity.Register(paymentRegistrationRequest);

            var user = new User
            {
                ApplicationUserId = response.UserId,
                ExperianceYears = paymentRegistrationRequest.ExperianceYears
            };

            await _userRepository.CreateAsync(user);

            var paymentPoint = _mapper.Map<PaymentPoint>(paymentRegistrationRequest);
            paymentPoint.UserId = user.Id;

            await _paymentPointRepository.CreateAsync(paymentPoint);

            return response;
        }
    }
}
