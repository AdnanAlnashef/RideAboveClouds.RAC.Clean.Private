using RideAboveClouds.RAC.DashBord.Auth;
using RideAboveClouds.RAC.DashBord.Filters;
using RideAboveClouds.RAC.DashBord.Handlers;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Middleware;
using RideAboveClouds.RAC.DashBord.Services.Auth;
using RideAboveClouds.RAC.DashBord.Services.Base;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});

// έν builder.Services.AddControllersWithViews()
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<TokenHelper>();

//builder.Services.AddScoped<BaseApiException>();

builder.Services.AddTransient<AuthTokenHandler>();

builder.Services.AddHttpClient<IClient, Client>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7034/");
}).AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddScoped<IAuthService, AuthService>();



var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
