using Microsoft.AspNetCore.Mvc;

namespace RideAboveClouds.RAC.DashBord.Middleware.Models
{
    public class CustomValidationProblemDetails : ProblemDetails
    {
        public CustomValidationProblemDetails() { }
        public CustomValidationProblemDetails(IDictionary<string, string[]> errors)
        {
            Errors = errors;
        }

        public IDictionary<string, string[]> Errors { get; set; } = new Dictionary<string, string[]>();
    }
}
