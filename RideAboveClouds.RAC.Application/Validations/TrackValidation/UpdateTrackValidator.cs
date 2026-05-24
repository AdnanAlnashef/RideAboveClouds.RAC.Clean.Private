using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;

namespace RideAboveClouds.RAC.Application.Validations.TrackValidation
{
    public class UpdateTrackValidator : AbstractValidator<UpdateTrackDto>
    {
        public UpdateTrackValidator()
        {
            RuleFor(x => x.StartingAreaLatitude)
                .NotEmpty().WithMessage("Latitude is required.")
                .InclusiveBetween(-90, 90)
                .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.EndingAreaLatitude)
                .NotEmpty().WithMessage("Latitude is required.")
                .InclusiveBetween(-90, 90)
                .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.StartingAreaLongitude)
                .NotEmpty().WithMessage("Longitude is required.")
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180.");

            RuleFor(x => x.EndingAreaLongitude)
                .NotEmpty().WithMessage("Longitude is required.")
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180.");

            RuleFor(x => x.TotalDistance)
                .NotEmpty().WithMessage("Total distance is required.");

            RuleFor(x => x.ExpectedTime)
                .NotEmpty().WithMessage("ExpectedTime is required.");

            RuleFor(x => x.StartingPointId)
                .NotEmpty().WithMessage("Starting point is required.")
                .GreaterThan(0).WithMessage("StartingPointId must be valid");

            RuleFor(x => x.EndingPointId)
                .NotEmpty().WithMessage("Ending point is required.")
                .GreaterThan(0).WithMessage("EndingPointId must be valid");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be valid");
        }
    }
}
