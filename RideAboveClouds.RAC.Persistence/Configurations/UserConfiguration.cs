using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasData(
                new User(1, 0, "be95b123-31f7-4311-ae7d-5ebd2199651c"),
                new User(2, 0, "74a0a61f-0efc-4fb8-8d56-13a63b01cd2c"),
                new User(3, 0, "bf5a6e63-bed7-46fb-9445-6d1131ee5066")
            );
        }
    }
}