using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Persistence.DatabaseContext
{
    public class RACDatabaseContext : DbContext
    {
        private readonly IUserServiceIdentity _userService;

        public RACDatabaseContext(DbContextOptions<RACDatabaseContext> options, IUserServiceIdentity userService) : base(options)
        {
            _userService = userService;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<PaymentPoint> PaymentPoints { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Governorate> Governorates { get; set; }
        public DbSet<SponsoringCompany> SponsoringCompanies { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<TripRequest> TripRequests { get; set; }
        public DbSet<TripReview> TripReviews { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportingDecision> ReportingDecisions { get; set; }
        public DbSet<Penalty> Penalties { get; set; }
        public DbSet<RiderPackage> RiderPackages { get; set; }
        public DbSet<RiderPackagePlan> RiderPackagePlans { get; set; }
        public DbSet<Shope> Shopes { get; set; }
        public DbSet<ShopePachagePlan> ShopePachagePlans { get; set; }
        public DbSet<ShopePackage> ShopePackages { get; set; }
        public DbSet<ProccesPayment> ProccesPayments { get; set; }
        public DbSet<SupervisorMission> SupervisorMissions { get; set; }
        public DbSet<SubscriptionTrip> SubscriptionTrips { get; set; }
        public DbSet<SponsorshipRequest> SponsorshipRequests { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<BanRiderRequest> BanRiderRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                    .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

                base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RACDatabaseContext).Assembly);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in base.ChangeTracker.Entries<BaseEntity>()
                .Where(q => q.State == EntityState.Added || q.State == EntityState.Modified))
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTime.Now;
                    entry.Entity.CreatedBy = _userService.UserId;
                }
                entry.Entity.ModifiedDate = DateTime.Now;
                entry.Entity.ModifiedBy = _userService.UserId;
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
