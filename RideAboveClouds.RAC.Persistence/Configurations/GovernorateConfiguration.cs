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
    public class GovernorateConfiguration : IEntityTypeConfiguration<Governorate>
    {
        public void Configure(EntityTypeBuilder<Governorate> builder)
        {
            builder.HasData(
                new Governorate
                {
                    Id = 1,
                    Name = "Damascus"
                },
                new Governorate
                {
                    Id = 2,
                    Name = "Rif Dimashq"
                },
                new Governorate
                {
                    Id = 3,
                    Name = "Aleppo"
                },
                new Governorate
                {
                    Id = 4,
                    Name = "Idlib"
                },
                new Governorate
                {
                    Id = 5,
                    Name = "Latakia"
                },
                new Governorate
                {
                    Id = 6,
                    Name = "Tartus"
                },
                new Governorate
                {
                    Id = 7,
                    Name = "Homs"
                },
                new Governorate
                {
                    Id = 8,
                    Name = "Hama"
                },
                new Governorate
                {
                    Id = 9,
                    Name = "Raqqa"
                },
                new Governorate
                {
                    Id = 10,
                    Name = "Deir ez-Zor"
                },
                new Governorate
                {
                    Id = 11,
                    Name = "Hasakah"
                },
                new Governorate
                {
                    Id = 12,
                    Name = "Quneitra"
                },
                new Governorate
                {
                    Id = 13,
                    Name = "As-Suwayda"
                },
                new Governorate
                {
                    Id = 14,
                    Name = "Daraa"
                }
            );
        }
    }
}
