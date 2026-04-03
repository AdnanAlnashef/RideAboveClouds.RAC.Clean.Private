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
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData(
                new IdentityUserRole<string>
                {
                    RoleId = "3e7462e0-7266-43f5-953a-a7ebba217605",
                    UserId = "bf5a6e63-bed7-46fb-9445-6d1131ee5066"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "f40de833-06d3-4a30-bee2-20b25017528e",
                    UserId = "74a0a61f-0efc-4fb8-8d56-13a63b01cd2c"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "d3dcbc1d-12fd-40a1-9366-76bb0961229b",
                    UserId = "be95b123-31f7-4311-ae7d-5ebd2199651c"
                }
            );
        }
    }
}
