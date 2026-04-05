using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Exceptions;

namespace RideAboveClouds.RAC.Application.Features.User.Commands.ChangeIsActiveForUser
{
    public class ChangeIsActiveForUserCommandHandler : IRequestHandler<ChangeIsActiveForUserCommand, Unit>
    {
        private readonly IUserRepository _userRepository;
        public readonly IIdentityService _identityService;

        public ChangeIsActiveForUserCommandHandler(IUserRepository userRepository, IIdentityService identityService)
        {
            _userRepository = userRepository;
            _identityService = identityService;
        }

        public async Task<Unit> Handle(ChangeIsActiveForUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (user is null)
                throw new NotFoundException("The User", request.UserId);

            await _identityService.ChangeIsActiveForUser(user.ApplicationUserId, request.IsActive);

            return Unit.Value;
        }
    }
}
