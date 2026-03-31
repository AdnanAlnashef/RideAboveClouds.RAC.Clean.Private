using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
