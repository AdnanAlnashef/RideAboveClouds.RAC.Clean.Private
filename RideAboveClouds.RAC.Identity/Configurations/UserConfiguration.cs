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
            var defaultPassword = hasher.HashPassword(null, "P@ssword123");

            var users = new List<ApplicationUser>();

            users.Add(new ApplicationUser
            {
                Id = "be95b123-31f7-4311-ae7d-5ebd2199651c",
                Email = "superadmin@rac.com",
                NormalizedEmail = "SUPERADMIN@RAC.COM",
                FirstName = "System",
                LastName = "SuperAdmin",
                DisplayName = "SuperAdmin",
                UserName = "superadmin@rac.com",
                NormalizedUserName = "SUPERADMIN@RAC.COM",
                PasswordHash = defaultPassword,
                EmailConfirmed = true,
                Banned = false,
                IsActive = true,
                GovernorateId = 2,
                PhotoUrl = "null",
                NationalId = "01040705236",
                PhoneNumber = "01000000000"
            });

            for (int i = 1; i <= 14; i++)
            {
                users.Add(new ApplicationUser
                {
                    Id = $"a0000000-0000-0000-0000-0000000000{i:D2}",
                    Email = $"admin{i}@rac.com",
                    NormalizedEmail = $"ADMIN{i}@RAC.COM",
                    FirstName = "Admin",
                    LastName = i.ToString(),
                    DisplayName = $"Admin {i}",
                    UserName = $"admin{i}@rac.com",
                    NormalizedUserName = $"ADMIN{i}@RAC.COM",
                    PasswordHash = defaultPassword,
                    EmailConfirmed = true,
                    Banned = false,
                    IsActive = true,
                    GovernorateId = i,
                    PhotoUrl = "null",
                    NationalId = $"100000000{i:D2}",
                    PhoneNumber = $"011000000{i:D2}"
                });
            }

            for (int gov = 1; gov <= 14; gov++)
            {
                for (int s = 1; s <= 3; s++)
                {
                    string supervisorName = $"Supervisor{gov}{s}";
                    users.Add(new ApplicationUser
                    {
                        Id = $"b0000000-0000-0000-0000-00000000{gov:D2}{s:D2}",
                        Email = $"{supervisorName.ToLower()}@rac.com",
                        NormalizedEmail = $"{supervisorName.ToUpper()}@RAC.COM",
                        FirstName = "Supervisor",
                        LastName = $"{gov}{s}",
                        DisplayName = supervisorName,
                        UserName = $"{supervisorName.ToLower()}@rac.com",
                        NormalizedUserName = $"{supervisorName.ToUpper()}@RAC.COM",
                        PasswordHash = defaultPassword,
                        EmailConfirmed = true,
                        Banned = false,
                        IsActive = true,
                        GovernorateId = gov,
                        PhotoUrl = "null",
                        NationalId = $"2000000{gov:D2}{s:D2}",
                        PhoneNumber = $"0120000{gov:D2}{s:D2}"
                    });
                }
            }

            for (int gov = 1; gov <= 14; gov++)
            {
                for (int r = 1; r <= 5; r++)
                {
                    string riderName = $"Rider{gov}{r}";
                    users.Add(new ApplicationUser
                    {
                        Id = $"c0000000-0000-0000-0000-00000000{gov:D2}{r:D2}",
                        Email = $"{riderName.ToLower()}@rac.com",
                        NormalizedEmail = $"{riderName.ToUpper()}@RAC.COM",
                        FirstName = "Rider",
                        LastName = $"{gov}{r}",
                        DisplayName = riderName,
                        UserName = $"{riderName.ToLower()}@rac.com",
                        NormalizedUserName = $"{riderName.ToUpper()}@RAC.COM",
                        PasswordHash = defaultPassword,
                        EmailConfirmed = true,
                        Banned = false,
                        IsActive = true,
                        GovernorateId = gov,
                        PhotoUrl = "null",
                        NationalId = $"3000000{gov:D2}{r:D2}",
                        PhoneNumber = $"0150000{gov:D2}{r:D2}"
                    });
                }
            }

            builder.HasData(users);
        }
    }
}