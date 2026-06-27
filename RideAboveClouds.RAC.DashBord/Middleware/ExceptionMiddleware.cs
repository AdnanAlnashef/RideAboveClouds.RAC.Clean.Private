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
                        message = problem?.Title ?? problem?.Detail ?? ex.Message;
                    }
                }
                catch
                {
                    // API may return plain JSON { "Message": "..." } for 403
                }

                if (ex.StatusCode == 403 && !string.IsNullOrWhiteSpace(ex.Response))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(ex.Response);
                        if (doc.RootElement.TryGetProperty("Message", out var msgProp))
                        {
                            var apiMessage = msgProp.GetString();
                            if (!string.IsNullOrWhiteSpace(apiMessage))
                                message = apiMessage;
                        }
                    }
                    catch { /* ignore */ }
                }

                context.Session.SetString("ErrorMessage", message);

                context.Response.Redirect(
                    context.Request.Headers["Referer"].ToString());

                return;
            }
        }
    }
}