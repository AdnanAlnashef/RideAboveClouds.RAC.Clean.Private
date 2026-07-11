using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Persistence.DatabaseContext;
using RideAboveClouds.RAC.Persistence.Repositories;

namespace RideAboveClouds.RAC.Persistence
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistenceService(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<RACDatabaseContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("RACDatabaseConnectionString"));
            });

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<ISponsoringCompanyRepository, SponsoringCompanyRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPaymentPointRepository, PaymentPointRepository>();
            services.AddScoped<ITripRepository, TripRepository>();
            services.AddScoped<ITrackRepository, TrackRepository>();
            services.AddScoped<IShopePackagePlanRepository, ShopePackagePlanRepository>();
            services.AddScoped<IGovernorateRepository, GovernorateRepository>();
            services.AddScoped<IAreaRepository, AreaRepository>();
            services.AddScoped<IRiderPackagePlanRepository, RiderPackagePlanRepository>();
            services.AddScoped<IPaymentPointRepository, PaymentPointRepository>();
            services.AddScoped<IShopePackageRepository, ShopePackageRepository>();
            services.AddScoped<IShopeRepository, ShopeRepository>();
            services.AddScoped<ISubscriptionTripRepository, SubscriptionTripRepository>();
            services.AddScoped<IRiderPackageRepository, RiderPackageRepository>();
            services.AddScoped<IProccesPaymentRepository, ProccesPaymentRepository>();
            services.AddScoped<ITripRequestRepository, TripRequestRepository>();
            services.AddScoped<ITripReviewRepository, TripReviewRepository>();
            services.AddScoped<ISupervisorMissionRepository, SupervisorMissionRepository>();
            services.AddScoped<ISponsorshipRequestRepository, SponsorshipRequestRepository>();
            services.AddScoped<IBanRiderRequestRepository, BanRiderRequestRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IReportingDecisionRepository, ReportingDecisionRepository>();
            services.AddScoped<IPenaltyRepository, PenaltyRepository>();

            return services;
        }
    }
}
