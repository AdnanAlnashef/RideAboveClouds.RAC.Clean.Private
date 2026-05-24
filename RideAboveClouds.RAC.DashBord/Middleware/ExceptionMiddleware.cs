using System.Net;
using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.DashBord.Middleware.Models;

namespace RideAboveClouds.RAC.DashBord.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
        {
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;

            CustomValidationProblemDetails problem = new();

            switch (ex)
            {
                case BadRequestException badRequestException:

                    statusCode = HttpStatusCode.BadRequest;

                    problem = new CustomValidationProblemDetails
                    {
                        Title = badRequestException.Message,
                        Status = (int)statusCode,
                        Type = nameof(BadRequestException),
                        Detail = badRequestException.InnerException?.Message,
                        Errors = badRequestException.ValidationErrors
                    };

                    break;

                case NotFoundException notFoundException:

                    statusCode = HttpStatusCode.NotFound;

                    problem = new CustomValidationProblemDetails
                    {
                        Title = notFoundException.Message,
                        Status = (int)statusCode,
                        Type = nameof(NotFoundException),
                        Detail = notFoundException.InnerException?.Message
                    };

                    break;

                // FOREIGN KEY DELETE EXCEPTION
                case DbUpdateException dbUpdateException
                    when dbUpdateException.InnerException != null &&
                    (
                        dbUpdateException.InnerException.Message.Contains("FOREIGN KEY") ||
                        dbUpdateException.InnerException.Message.Contains("REFERENCE")
                    ):

                    statusCode = HttpStatusCode.BadRequest;

                    problem = new CustomValidationProblemDetails
                    {
                        Title = "Cannot delete this record",
                        Status = (int)statusCode,
                        Type = nameof(DbUpdateException),
                        Detail = "This record is linked to other records and Cascade Delete is not enabled."
                    };

                    break;

                default:

                    problem = new CustomValidationProblemDetails
                    {
                        Title = ex.Message,
                        Status = (int)statusCode,
                        Type = nameof(HttpStatusCode.InternalServerError),
                        Detail = ex.InnerException?.Message ?? ex.Message
                    };

                    break;
            }

            if (!httpContext.Response.HasStarted)
            {
                httpContext.Response.Clear();

                httpContext.Response.StatusCode = (int)statusCode;

                httpContext.Response.ContentType = "application/json";

                await httpContext.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}