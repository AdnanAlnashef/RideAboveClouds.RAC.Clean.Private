using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RideAboveClouds.RAC.Identity.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = "3e7462e0-7266-43f5-953a-a7ebba217605",
                    Name = "Rider",
                    NormalizedName = "RIDER"
                },
                new IdentityRole
                {
                    Id = "500bd099-acde-4ab5-a043-1a2b48e4ecdf",
                    Name = "Supervisor",
                    NormalizedName = "SUPERVISOR"
                },
                new IdentityRole
                {
                    Id = "a4d5451b-2ae5-496d-bae0-81c273759f7f",
                    Name = "Company",
                    NormalizedName = "COMPANY"
                },
                new IdentityRole
                {
                    Id = "e77f6f84-8791-4d36-9f21-3305a0de2216",
                    Name = "PaymentPoint",
                    NormalizedName = "PAYMENTPOINT"
                },
                new IdentityRole
                {
                    Id = "f40de833-06d3-4a30-bee2-20b25017528e",
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR"
                },
                new IdentityRole
                {
                    Id = "d3dcbc1d-12fd-40a1-9366-76bb0961229b",
                    Name = "SuperAdmin",
                    NormalizedName = "SUPERADMIN"
                }
            );
        }
    }
}
