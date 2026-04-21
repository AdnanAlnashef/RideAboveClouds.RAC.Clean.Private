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
                new Governorate("Damascus"),
                new Governorate("Rif Dimashq"),
                new Governorate("Aleppo"),
                new Governorate("Idlib"),
                new Governorate("Latakia"),
                new Governorate("Tartus"),
                new Governorate("Homs"),
                new Governorate("Hama"),
                new Governorate("Raqqa"),
                new Governorate("Deir ez-Zor"),
                new Governorate("Hasakah"),
                new Governorate("Quneitra"),
                new Governorate("As-Suwayda"),
                new Governorate("Daraa")
            );
        }
    }
}