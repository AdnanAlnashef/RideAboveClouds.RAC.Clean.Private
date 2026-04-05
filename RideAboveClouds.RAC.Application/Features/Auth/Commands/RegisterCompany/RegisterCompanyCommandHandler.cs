using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCompany
{
    public class RegisterCompanyCommandHandler : IRequestHandler<RegisterCompanyCommand, Unit>
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public RegisterCompanyCommandHandler(ICompanyRepository companyRepository, IUserRepository userRepository,
            IAuthService authService, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _userRepository = userRepository;
            _authService = authService;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(RegisterCompanyCommand request, CancellationToken cancellationToken)
        {
            var company = _mapper.Map<CompanyRegistrationRequest>(request);

            var response = await _authService.Register(company);

            var user = new Domain.User
            {
                ExperianceYears = request.ExperianceYears,
                ApplicationUserId = response.UserId
            };

            await _userRepository.CreateAsync(user);

            var sponsoringCompany = _mapper.Map<SponsoringCompany>(request);
            sponsoringCompany.CompanyActorId = user.Id;

            await _companyRepository.CreateAsync(sponsoringCompany);

            return Unit.Value;
        }
    }
}
