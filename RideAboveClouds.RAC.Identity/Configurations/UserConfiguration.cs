using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideAboveClouds.RAC.Identity.Models;

namespace RideAboveClouds.RAC.Identity.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            builder.HasData(
                new ApplicationUser
                {
                    Id = "be95b123-31f7-4311-ae7d-5ebd2199651c",
                    Email = "superadmin@rac.com",
                    NormalizedEmail = "SUPERADMIN@RAC.COM",
                    FirstName = "System",
                    LastName = "SuperAdmin",
                    DisplayName = "SuperAdmin",
                    UserName = "superadmin@rac.com",
                    NormalizedUserName = "SUPERADMIN@RAC.COM",
                    PasswordHash = hasher.HashPassword(null, "P@ssword123"),
                    EmailConfirmed = true,
                    Banned = false,
                    IsActive = true,
                    GovernorateId = 2,
                    PhotoUrl = "null",
                    NationalId = "01040705236"
                },
                new ApplicationUser
                {
                    Id = "74a0a61f-0efc-4fb8-8d56-13a63b01cd2c",
                    Email = "admin@rac.com",
                    NormalizedEmail = "ADMIN@RAC.COM",
                    FirstName = "System",
                    LastName = "Admin",
                    DisplayName = "Admin",
                    UserName = "admin@rac.com",
                    NormalizedUserName = "ADMIN@RAC.COM",
                    PasswordHash = hasher.HashPassword(null, "P@ssword123"),
                    EmailConfirmed = true,
                    Banned = false,
                    IsActive = true,
                    GovernorateId = 1,
                    PhotoUrl = "null",
                    NationalId = "01020304056"
                },
                new ApplicationUser
                {
                    Id = "bf5a6e63-bed7-46fb-9445-6d1131ee5066",
                    Email = "rider@rac.com",
                    NormalizedEmail = "RIDER@RAC.COM",
                    FirstName = "System",
                    LastName = "Rider",
                    DisplayName = "RiderRider",
                    UserName = "rider@rac.com",
                    NormalizedUserName = "RIDER@RAC.COM",
                    PasswordHash = hasher.HashPassword(null, "P@ssword123"),
                    EmailConfirmed = true,
                    Banned = false,
                    IsActive = true,
                    GovernorateId = 1,
                    PhotoUrl = "null",
                    NationalId = "01020804056"
                }
            );
        }
    }
}
