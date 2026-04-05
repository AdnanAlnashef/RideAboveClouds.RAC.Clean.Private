using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Exceptions;

namespace RideAboveClouds.RAC.Application.Features.User.Commands.ChangeBannedForUser
{
    public class ChangeBannedForUserCommandHandler : IRequestHandler<ChangeBannedForUserCommand, Unit>
    {
        private readonly IUserRepository _userRepository;
        private readonly IIdentityService _identityService;

        public ChangeBannedForUserCommandHandler(IUserRepository userRepository, IIdentityService identityService)
        {
            _userRepository = userRepository;
            _identityService = identityService;
        }

        public async Task<Unit> Handle(ChangeBannedForUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (user is null)
                throw new NotFoundException("The User", request.UserId);

            await _identityService.ChangeBannedForUser(user.ApplicationUserId, request.Banned);

            return Unit.Value;
        }
    }
}
