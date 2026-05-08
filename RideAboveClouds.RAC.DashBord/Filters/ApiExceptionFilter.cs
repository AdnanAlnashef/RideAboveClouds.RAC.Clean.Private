using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.SharedProject.Errors;

namespace RideAboveClouds.RAC.DashBord.Filters
{
    public class ApiExceptionFilter : IAsyncExceptionFilter
    {
        public Task OnExceptionAsync(ExceptionContext context)
        {
            // إذا ليست ApiException تجاهلها
            if (context.Exception is not ApiException apiEx)
                return Task.CompletedTask;

            ApiProblemDetails problem;

            // محاولة قراءة الـ response القادم من الـ API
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

            // إضافة الأخطاء إلى ModelState
            context.ModelState.AddModelError(string.Empty, problem.Title ?? "API Error");

            if (problem.Errors != null)
            {
                foreach (var error in problem.Errors)
                {
                    foreach (var msg in error.Value)
                    {
                        context.ModelState.AddModelError(error.Key, msg);
                    }
                }
            }

            // إرجاع نفس الصفحة مع الأخطاء
            context.Result = new ViewResult
            {
                ViewData = new ViewDataDictionary(
                    new EmptyModelMetadataProvider(),
                    context.ModelState)
            };

            context.ExceptionHandled = true;

            return Task.CompletedTask;
        }
    }
}