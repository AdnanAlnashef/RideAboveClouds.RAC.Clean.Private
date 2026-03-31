using Microsoft.AspNetCore.Mvc;

namespace RideAboveClouds.RAC.Api.Middleware.Models
{
    public class CustomValidationProblemDetails : ProblemDetails
    {
        public IDictionary<string, string[]> Errors { get; set; } = new Dictionary<string, string[]>();
    }
}
