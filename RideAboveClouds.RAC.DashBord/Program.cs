using RideAboveClouds.RAC.DashBord.Auth;
using RideAboveClouds.RAC.DashBord.Handlers;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Middleware;
using RideAboveClouds.RAC.DashBord.Services.Auth;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.Services.Layout;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Helpers
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TokenHelper>();

// Handlers
builder.Services.AddTransient<AuthTokenHandler>();
builder.Services.AddTransient<ApiExceptionHandler>();

// NSwag Client
builder.Services.AddHttpClient<IClient, Client>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7034/");
})
.AddHttpMessageHandler<AuthTokenHandler>()
.AddHttpMessageHandler<ApiExceptionHandler>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILayoutUserService, LayoutUserService>();
builder.Services.AddScoped<IGlobalSearchService, GlobalSearchService>();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.UseMiddleware<LayoutUserMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();