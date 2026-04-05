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
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCashPoint
{
    public class RegisterPaymentPointCommandHandler : IRequestHandler<RegisterPaymentPointCommand, Unit>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;
        private readonly IPaymentPointRepository _paymentPointRepository;
        private readonly IMapper _mapper;

        public RegisterPaymentPointCommandHandler(IUserRepository userRepository, IAuthService authService,
            IPaymentPointRepository paymentPointRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _paymentPointRepository = paymentPointRepository;
            _authService = authService;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(RegisterPaymentPointCommand request, CancellationToken cancellationToken)
        {
            var cashPointRequest = _mapper.Map<PaymentPointRegistrationRequest>(request);

            var applicationUser = await _authService.Register(cashPointRequest);

            var user = new Domain.User
            {
                ApplicationUserId = applicationUser.UserId
            };

            await _userRepository.CreateAsync(user);

            var cashPoint = _mapper.Map<PaymentPoint>(request);

            await _paymentPointRepository.CreateAsync(cashPoint);

            return Unit.Value;
        }
    }
}
