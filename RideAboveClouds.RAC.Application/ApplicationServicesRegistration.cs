using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Services;
using RideAboveClouds.RAC.Identity.Services;
using Unchase.Swashbuckle.AspNetCore.Extensions.Extensions;

namespace RideAboveClouds.RAC.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITripService, TripService>();
            services.AddScoped<ITrackService, TrackService>();
            services.AddScoped<IShopePackagePlanService, ShopePackagePlanService>();
            services.AddScoped<IGovernorateService, GovernorateService>();
            services.AddScoped<IAreaService, AreaService>();
            services.AddScoped<IRiderPackagePlanService, RiderPackagePlanService>();
            services.AddScoped<IPaymentPointService, PaymentPointService>();
            services.AddScoped<IShopeService, ShopeService>();
            services.AddScoped<IShopePackageService, ShopePackageService>();
            services.AddScoped<ISubscriptionTripService, SubscriptionTripService>();
            services.AddScoped<IRiderPackageService, RiderPackageService>();
            services.AddScoped<IProccesPaymentService, ProccesPaymentService>();
            services.AddScoped<IPaymentsInPaymentPointService, PaymentsInPaymentPointService>();
            services.AddScoped<ISponsoringCompanyService, SponsoringCompanyService>();
            services.AddScoped<ITripRequestService, TripRequestService>();
            services.AddScoped<ITripReviewService, TripReviewService>();
            services.AddScoped<ISupervisorMissionService, SupervisorMissionService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ISponsorshipRequestService, SponsorshipRequestService>();
            services.AddScoped<IBanRiderRequestService, BanRiderRequestService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IReportingDecisionService, ReportingDecisionService>();
            services.AddScoped<IDashboardStatsService, DashboardStatsService>();
            services.AddScoped<IPenaltyService, PenaltyService>();

            services.AddSwaggerGen(options =>
            {
                options.AddEnumsWithValuesFixFilters();
            });

            return services;
        }
    }
}
