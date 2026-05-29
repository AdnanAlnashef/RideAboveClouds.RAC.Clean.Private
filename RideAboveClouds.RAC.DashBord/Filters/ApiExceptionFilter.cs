using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.SharedProject.Errors;

namespace RideAboveClouds.RAC.DashBord.Filters
{
    public class ApiExceptionFilter : IAsyncExceptionFilter
    {
        public Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception is not ApiException apiEx)
                return Task.CompletedTask;

            if (apiEx.StatusCode == 200)
                return Task.CompletedTask;

            ApiProblemDetails problem;

            if (!string.IsNullOrWhiteSpace(apiEx.Response))
            {
                try
                {
                    problem = JsonSerializer.Deserialize<ApiProblemDetails>(
                        apiEx.Response,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new ApiProblemDetails
                        {
                            Title = apiEx.Message
                        };
                }
                catch
                {
                    problem = new ApiProblemDetails
                    {
                        Title = apiEx.Message
                    };
                }
            }
            else
            {
                problem = new ApiProblemDetails
                {
                    Title = apiEx.Message
                };
            }

            context.HttpContext.Session.SetString(
                "ErrorMessage",
                problem.Detail ??
                problem.Title ??
                "API Error"
            );

            var controllerName =
                context.RouteData.Values["controller"]?.ToString();

            context.Result = new RedirectToActionResult(
                "Index",
                controllerName,
                null
            );

            context.ExceptionHandled = true;

            return Task.CompletedTask;
        }
    }
}