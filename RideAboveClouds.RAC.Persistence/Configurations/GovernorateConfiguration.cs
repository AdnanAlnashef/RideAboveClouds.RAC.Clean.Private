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
                new Governorate(1, "Damascus"),
                new Governorate(2, "Rif Dimashq"),
                new Governorate(3,"Aleppo"),
                new Governorate(4, "Idlib"),
                new Governorate(5, "Latakia"),
                new Governorate(6, "Tartus"),
                new Governorate(7, "Homs"),
                new Governorate(8, "Hama"),
                new Governorate(9, "Raqqa"),
                new Governorate(10, "Deir ez-Zor"),
                new Governorate(11, "Hasakah"),
                new Governorate(12, "Quneitra"),
                new Governorate(13, "As-Suwayda"),
                new Governorate(14, "Daraa")
            );
        }
    }
}