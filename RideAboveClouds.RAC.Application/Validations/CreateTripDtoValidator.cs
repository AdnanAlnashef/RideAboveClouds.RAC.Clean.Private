using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Application.Validations
{
    using FluentValidation;
    using RideAboveClouds.RAC.Application.DTOs;
    using RideAboveClouds.RAC.Application.Models.TripDtos;

    public class CreateTripDtoValidator : AbstractValidator<CreateTripDto>
    {
        public CreateTripDtoValidator()
        {
            RuleFor(x => x.RangeRiders)
                .NotEmpty().WithMessage("RangeRiders is required");

            RuleFor(x => x.Cost)
                .GreaterThan(0).WithMessage("Cost must be greater than 0");

            RuleFor(x => x.DateTime)
                .NotEmpty().WithMessage("DateTime is required");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required");

            RuleFor(x => x.TripType)
                .NotEmpty().WithMessage("TripType is required");

            RuleFor(x => x.OriginatorId)
                .GreaterThan(0).WithMessage("OriginatorId must be valid");

            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("TrackId must be valid");
        }
    }
}
