using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace RideAboveClouds.RAC.Application.Features.User.Commands.ChangeBannedForUser
{
    public class ChangeBannedForUserCommand : IRequest<Unit>
    {
        public int UserId { get; set; }
        public bool Banned { get; set; }
    }
}
