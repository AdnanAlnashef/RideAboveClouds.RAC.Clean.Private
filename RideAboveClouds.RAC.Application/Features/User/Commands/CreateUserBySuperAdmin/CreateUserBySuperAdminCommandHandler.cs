using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Application.Models.Identity.Enums;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Features.User.Commands.CreateUserBySuperAdmin
{
    public class CreateUserBySuperAdminCommandHandler : IRequestHandler<CreateUserBySuperAdminCommand, string>
    {
        private readonly IIdentityService _identityService;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public CreateUserBySuperAdminCommandHandler(IIdentityService identityService, IUserRepository userRepository,
            IMapper mapper)
        {
            _identityService = identityService;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateUserBySuperAdminCommand request, CancellationToken cancellationToken)
        {
            var createRequest = _mapper.Map<CreateUserBySuperAdminRequest>(request);

            var userId = await _identityService.CreateUserAsync(createRequest);

            var user = new Domain.User
            {
                ApplicationUserId = userId,
                ExperianceYears = request.ExperianceYears
            };

            await _userRepository.CreateAsync(user);

            return userId;
        }
    }
}
