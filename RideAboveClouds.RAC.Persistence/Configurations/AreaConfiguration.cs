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
    public class AreaConfiguration : IEntityTypeConfiguration<Area>
    {
        public void Configure(EntityTypeBuilder<Area> builder)
        {
            builder.HasData(
                new Area { Id = 1, Name = "Al-Salihhia", GovernorateId = 1},
                new Area { Id = 2, Name = "Old-City", GovernorateId = 1 },
                new Area { Id = 3, Name = "Umayyad-Square", GovernorateId = 1 },
                new Area { Id = 4, Name = "Al-Hamidiyah Souq", GovernorateId = 1 },
                new Area { Id = 5, Name = "Bab Touma", GovernorateId = 1 },
                new Area { Id = 6, Name = "Bab Sharqi", GovernorateId = 1 },
                new Area { Id = 7, Name = "Mount Qasioun", GovernorateId = 1 },
                new Area { Id = 8, Name = "Mazzeh", GovernorateId = 1 },
                new Area { Id = 9, Name = "Al-Midan", GovernorateId = 1 },
                new Area { Id = 10, Name = "Sarouja", GovernorateId = 1 },
                new Area { Id = 11, Name = "Abu Rummaneh", GovernorateId = 1 },
                new Area { Id = 12, Name = "Kafr Sousa", GovernorateId = 1 },
                new Area { Id = 13, Name = "Barzeh", GovernorateId = 1 },
                new Area { Id = 14, Name = "Ruken Al-Din", GovernorateId = 1 },
                new Area { Id = 15, Name = "Jobar", GovernorateId = 1 },
                new Area { Id = 16, Name = "Qaboun", GovernorateId = 1 },
                new Area { Id = 17, Name = "Dummar", GovernorateId = 1 },
                new Area { Id = 18, Name = "Mezzeh HighWay", GovernorateId = 1 },
                new Area { Id = 19, Name = "Yarmouk Camp", GovernorateId = 1 },
                new Area { Id = 20, Name = "Marjeh Square", GovernorateId = 1 },
                new Area { Id = 21, Name = "Tishreen Park", GovernorateId = 1 },
                new Area { Id = 22, Name = "Al-Naser Street", GovernorateId = 1 },
                new Area { Id = 23, Name = "Al-Thawra Street", GovernorateId = 1 },
                new Area { Id = 24, Name = "Victoria Bridge", GovernorateId = 1 },
                new Area { Id = 25, Name = "Muhafaza Square", GovernorateId = 1 },
                new Area { Id = 26, Name = "Sabaa Bahrat Square", GovernorateId = 1 },
                new Area { Id = 27, Name = "Al-Jalaa Street", GovernorateId = 1 },
                new Area { Id = 28, Name = "Baghdad Street", GovernorateId = 1 },
                new Area { Id = 29, Name = "Malki", GovernorateId = 1 },
                new Area { Id = 30, Name = "Rawda Square", GovernorateId = 1 },
                new Area { Id = 31, Name = "Al-Jisr Al-Abyad", GovernorateId = 1 },


                new Area { Id = 32, Name = "Douma", GovernorateId = 2 },
                new Area { Id = 33, Name = "Harasta", GovernorateId = 2 },
                new Area { Id = 34, Name = "Daheat Qudsaya", GovernorateId = 2 },
                new Area { Id = 35, Name = "Al-Tall", GovernorateId = 2 },
                new Area { Id = 36, Name = "Darayya", GovernorateId = 2 },
                new Area { Id = 37, Name = "Kiswah", GovernorateId = 2 },
                new Area { Id = 38, Name = "Yabroud", GovernorateId = 2 },
                new Area { Id = 39, Name = "Maaloula", GovernorateId = 2 },
                new Area { Id = 40, Name = "Al-Nabek", GovernorateId = 2 },
                new Area { Id = 41, Name = "Deir Attiyeh", GovernorateId = 2 },
                new Area { Id = 42, Name = "Qatana", GovernorateId = 2 },
                new Area { Id = 43, Name = "Artouz", GovernorateId = 2 },
                new Area { Id = 44, Name = "Zabadani", GovernorateId = 2 },
                new Area { Id = 45, Name = "Madaya", GovernorateId = 2 },
                new Area { Id = 46, Name = "Serghaya", GovernorateId = 2 },
                new Area { Id = 47, Name = "Jaramana", GovernorateId = 2 },
                new Area { Id = 48, Name = "Sahnaya", GovernorateId = 2 },
                new Area { Id = 49, Name = "Kafr Batna", GovernorateId = 2 },
                new Area { Id = 50, Name = "Zamalka", GovernorateId = 2 },
                new Area { Id = 51, Name = "Irbin", GovernorateId = 2 },
                new Area { Id = 52, Name = "Beit Sahm", GovernorateId = 2 },
                new Area { Id = 53, Name = "Babbila", GovernorateId = 2 },
                new Area { Id = 54, Name = "Yalda", GovernorateId = 2 },
                new Area { Id = 55, Name = "Al-Malihah", GovernorateId = 2 },
                new Area { Id = 56, Name = "Khan Al-Shih", GovernorateId = 2 },
                new Area { Id = 57, Name = "Bloudan", GovernorateId = 2 },
                new Area { Id = 58, Name = "Rankous", GovernorateId = 2 },
                new Area { Id = 59, Name = "Assal Al-Ward", GovernorateId = 2 },


                new Area { Id = 60, Name = "Old City", GovernorateId = 3 },
                new Area { Id = 61, Name = "Al-Madina Souq", GovernorateId = 3 },
                new Area { Id = 62, Name = "Baron Hotel", GovernorateId = 3 },
                new Area { Id = 63, Name = "Al-Jdeida", GovernorateId = 3 },


                new Area { Id = 64, Name = "Idlib City Center", GovernorateId = 4 },
                new Area { Id = 65, Name = "Maarat al-Numan", GovernorateId = 4 },
                new Area { Id = 66, Name = "Tell Mardikh", GovernorateId = 4 },
                new Area { Id = 67, Name = "Jist Al-Shoughur", GovernorateId = 4 },


                new Area { Id = 68, Name = "Al-Bukamal", GovernorateId = 10 },
                new Area { Id = 69, Name = "Al-Mayadin", GovernorateId = 10 }
            );
        }
    }
}
