using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RideAboveClouds.RAC.Identity.DbContext
{
    public class RACIdentityDbContext : IdentityDbContext
    {
        public RACIdentityDbContext(DbContextOptions<RACIdentityDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(RACIdentityDbContext).Assembly);
        }
    }
}
