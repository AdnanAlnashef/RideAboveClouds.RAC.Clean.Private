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
                new Area("Al-Salihhia", 1),
                new Area("Old-City", 1),
                new Area("Umayyad-Square", 1),
                new Area("Al-Hamidiyah Souq", 1),
                new Area("Bab Touma", 1),
                new Area("Bab Sharqi", 1),
                new Area("Mount Qasioun", 1),
                new Area("Mazzeh", 1),
                new Area("Al-Midan", 1),
                new Area("Sarouja", 1),
                new Area("Abu Rummaneh", 1),
                new Area("Kafr Sousa", 1),
                new Area("Barzeh", 1),
                new Area("Ruken Al-Din", 1),
                new Area("Jobar", 1),
                new Area("Qaboun", 1),
                new Area("Dummar", 1),
                new Area("Mezzeh HighWay", 1),
                new Area("Yarmouk Camp", 1),
                new Area("Marjeh Square", 1),
                new Area("Tishreen Park", 1),
                new Area("Al-Naser Street", 1),
                new Area("Al-Thawra Street", 1),
                new Area("Victoria Bridge", 1),
                new Area("Muhafaza Square", 1),
                new Area("Sabaa Bahrat Square", 1),
                new Area("Al-Jalaa Street", 1),
                new Area("Baghdad Street", 1),
                new Area("Malki", 1),
                new Area("Rawda Square", 1),
                new Area("Al-Jisr Al-Abyad", 1),

                new Area("Douma", 2),
                new Area("Harasta", 2),
                new Area("Daheat Qudsaya", 2),
                new Area("Al-Tall", 2),
                new Area("Darayya", 2),
                new Area("Kiswah", 2),
                new Area("Yabroud", 2),
                new Area("Maaloula", 2),
                new Area("Al-Nabek", 2),
                new Area("Deir Attiyeh", 2),
                new Area("Qatana", 2),
                new Area("Artouz", 2),
                new Area("Zabadani", 2),
                new Area("Madaya", 2),
                new Area("Serghaya", 2),
                new Area("Jaramana", 2),
                new Area("Sahnaya", 2),
                new Area("Kafr Batna", 2),
                new Area("Zamalka", 2),
                new Area("Irbin", 2),
                new Area("Beit Sahm", 2),
                new Area("Babbila", 2),
                new Area("Yalda", 2),
                new Area("Al-Malihah", 2),
                new Area("Khan Al-Shih", 2),
                new Area("Bloudan", 2),
                new Area("Rankous", 2),
                new Area("Assal Al-Ward", 2),

                new Area("Old City", 3),
                new Area("Al-Madina Souq", 3),
                new Area("Baron Hotel", 3),
                new Area("Al-Jdeida", 3),

                new Area("Idlib City Center", 4),
                new Area("Maarat al-Numan", 4),
                new Area("Tell Mardikh", 4),
                new Area("Jist Al-Shoughur", 4),

                new Area("Al-Bukamal", 10),
                new Area("Al-Mayadin", 10)
            );
        }
    }
}