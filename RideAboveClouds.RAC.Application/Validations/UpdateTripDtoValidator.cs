using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using RideAboveClouds.RAC.Application;
using RideAboveClouds.RAC.Application.Models.TripDtos;

namespace RideAboveClouds.RAC.Application.Validations
{
  
    public class UpdateTripDtoValidator : AbstractValidator<UpdateTripDto>
    {
        public UpdateTripDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.RangeRiders)
                .NotEmpty();

            RuleFor(x => x.Cost)
                .GreaterThan(0);

            RuleFor(x => x.DateTime)
                .NotEmpty();

            RuleFor(x => x.Status)
                .NotEmpty();

            RuleFor(x => x.TripType)
                .NotEmpty();


            RuleFor(x => x.TrackId)
                .GreaterThan(0);
        }
    }
}
