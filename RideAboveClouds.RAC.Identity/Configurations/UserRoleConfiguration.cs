using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RideAboveClouds.RAC.Identity.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            var userRoles = new List<IdentityUserRole<string>>();

            userRoles.Add(new IdentityUserRole<string>
            {
                RoleId = "d3dcbc1d-12fd-40a1-9366-76bb0961229b",
                UserId = "be95b123-31f7-4311-ae7d-5ebd2199651c"
            });

            for (int i = 1; i <= 14; i++)
            {
                userRoles.Add(new IdentityUserRole<string>
                {
                    RoleId = "f40de833-06d3-4a30-bee2-20b25017528e",
                    UserId = $"a0000000-0000-0000-0000-0000000000{i:D2}"
                });
            }

            for (int gov = 1; gov <= 14; gov++)
            {
                for (int s = 1; s <= 3; s++)
                {
                    userRoles.Add(new IdentityUserRole<string>
                    {
                        RoleId = "500bd099-acde-4ab5-a043-1a2b48e4ecdf",
                        UserId = $"b0000000-0000-0000-0000-00000000{gov:D2}{s:D2}"
                    });
                }
            }

            for (int gov = 1; gov <= 14; gov++)
            {
                for (int r = 1; r <= 5; r++)
                {
                    userRoles.Add(new IdentityUserRole<string>
                    {
                        RoleId = "3e7462e0-7266-43f5-953a-a7ebba217605",
                        UserId = $"c0000000-0000-0000-0000-00000000{gov:D2}{r:D2}"
                    });
                }
            }

            builder.HasData(userRoles);
        }
    }
}