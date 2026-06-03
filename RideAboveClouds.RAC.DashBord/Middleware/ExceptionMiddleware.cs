using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ApiException<CustomValidationProblemDetails> ex)
            {
                var message = ex.Result?.Title ?? ex.Message;

                if (ex.Result?.Errors?.Any() == true)
                {
                    message = string.Join("<br>",
                        ex.Result.Errors.SelectMany(x => x.Value));
                }

                context.Session.SetString("ErrorMessage", message);

                context.Response.Redirect(
                    context.Request.Headers["Referer"].ToString());

                return;
            }
            catch (ApiException ex)
            {
                string message = ex.Message;

                try
                {
                    var problem = JsonSerializer.Deserialize<ValidationProblemDetails>(
                        ex.Response);

                    if (problem?.Errors?.Any() == true)
                    {
                        message = string.Join("<br>",
                            problem.Errors.SelectMany(x => x.Value));
                    }
                    else
                    {
                        message = problem?.Title ?? ex.Message;
                    }
                }
                catch
                {
                }

                context.Session.SetString("ErrorMessage", message);

                context.Response.Redirect(
                    context.Request.Headers["Referer"].ToString());

                return;
            }
        }
    }
}