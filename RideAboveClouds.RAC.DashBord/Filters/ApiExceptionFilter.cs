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
            // إذا لم يكن ApiException تجاهله
            if (context.Exception is not ApiException apiEx)
                return Task.CompletedTask;

            ApiProblemDetails problem;

            // محاولة قراءة Response القادم من الـ API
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

            // تخزين رسالة الخطأ داخل TempData
            context.HttpContext.Session.SetString(
                "ErrorMessage",
                problem.Detail ??
                problem.Title ??
                "API Error"
            );

            // اسم الكنترولر الحالي
            var controllerName =
                context.RouteData.Values["controller"]?.ToString();

            // إعادة التوجيه لنفس الكنترولر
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