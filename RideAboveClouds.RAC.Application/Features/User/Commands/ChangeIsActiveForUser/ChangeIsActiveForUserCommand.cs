using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace RideAboveClouds.RAC.Application.Features.User.Commands.ChangeIsActiveForUser
{
    public class ChangeIsActiveForUserCommand : IRequest<Unit>
    {
        public int UserId { get; set; }
        public bool IsActive { get; set; }
    }
}
