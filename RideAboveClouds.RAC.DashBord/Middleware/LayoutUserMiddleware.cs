using RideAboveClouds.RAC.DashBord.Services.Layout;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Middleware
{
    public class LayoutUserMiddleware
    {
        public const string LayoutUserItemKey = "LayoutUser";
        private readonly RequestDelegate _next;

        public LayoutUserMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ILayoutUserService layoutUserService)
        {
            if (context.Request.Cookies.ContainsKey("AccessToken"))
            {
                try
                {
                    context.Items[LayoutUserItemKey] = await layoutUserService.GetCurrentUserAsync();
                }
                catch
                {
                    context.Items[LayoutUserItemKey] = LayoutUserViewModel.Guest();
                }
            }

            await _next(context);
        }
    }
}
