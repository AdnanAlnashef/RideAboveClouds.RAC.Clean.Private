using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace RideAboveClouds.RAC.SharedProject.Errors
{
    public class ApiProblemDetails : ValidationProblemDetails
    {
        public bool Success { get; set; } = false;
        public ApiProblemDetails() { }
        public ApiProblemDetails(IDictionary<string, string[]> errors) : base(errors)
        {
            Success = false;
        }
    }
}
