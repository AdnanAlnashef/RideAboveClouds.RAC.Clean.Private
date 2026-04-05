using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Features.User.Queries.GetUserDetails
{
    public record GetUserDetailsQuery(string Id) : IRequest<UserDto>;
}
