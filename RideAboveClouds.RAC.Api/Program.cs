using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware;
using RideAboveClouds.RAC.Application;
using RideAboveClouds.RAC.Identity;
using RideAboveClouds.RAC.Persistence;
using RideAboveClouds.RAC.SharedProject.Errors;
using RideAboveClouds.RAC.Api.Hubs;
using RideAboveClouds.RAC.Api.Services;
using RideAboveClouds.RAC.Application.Contracts.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddPersistenceService(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddScoped<INotificationHubService, NotificationHubService>();

builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(x =>
            x.Value.Errors.Count > 0)
                                .ToDictionary(
                                    x => x.Key,
                                    x =>
                        x.Value.Errors.Select(e => e.ErrorMessage).ToArray());

        var problem = new ApiProblemDetails(errors)
        {
            Title = "Validation Failed",
            Status = StatusCodes.Status400BadRequest
        };

        return new BadRequestObjectResult(problem);
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("all", builder => builder.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("all");

app.UseAuthentication();

app.UseAuthorization();

app.MapHub<NotificationHub>("/hubs/notifications");
app.MapControllers();

app.Run();
