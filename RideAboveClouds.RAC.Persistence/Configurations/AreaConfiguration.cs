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
                new Area(1, "Al-Salihhia", 1),
                new Area(2, "Old-City", 1),
                new Area(3, "Umayyad-Square", 1),
                new Area(4, "Al-Hamidiyah Souq", 1),
                new Area(5, "Bab Touma", 1),
                new Area(6, "Bab Sharqi", 1),
                new Area(7, "Mount Qasioun", 1),
                new Area(8, "Mazzeh", 1),
                new Area(9, "Al-Midan", 1),
                new Area(10, "Sarouja", 1),
                new Area(11, "Abu Rummaneh", 1),
                new Area(12, "Kafr Sousa", 1),
                new Area(13, "Barzeh", 1),
                new Area(14, "Ruken Al-Din", 1),
                new Area(15, "Jobar", 1),
                new Area(16, "Qaboun", 1),
                new Area(17, "Dummar", 1),
                new Area(18, "Mezzeh HighWay", 1),
                new Area(19, "Yarmouk Camp", 1),
                new Area(20, "Marjeh Square", 1),
                new Area(21, "Tishreen Park", 1),
                new Area(22, "Al-Naser Street", 1),
                new Area(23, "Al-Thawra Street", 1),
                new Area(24, "Victoria Bridge", 1),
                new Area(25, "Muhafaza Square", 1),
                new Area(26, "Sabaa Bahrat Square", 1),
                new Area(27, "Al-Jalaa Street", 1),
                new Area(28, "Baghdad Street", 1),
                new Area(29, "Malki", 1),
                new Area(30, "Rawda Square", 1),
                new Area(31, "Al-Jisr Al-Abyad", 1),

                new Area(32, "Douma", 2),
                new Area(33, "Harasta", 2),
                new Area(34, "Daheat Qudsaya", 2),
                new Area(35, "Al-Tall", 2),
                new Area(36, "Darayya", 2),
                new Area(37, "Kiswah", 2),
                new Area(38, "Yabroud", 2),
                new Area(39, "Maaloula", 2),
                new Area(40, "Al-Nabek", 2),
                new Area(41, "Deir Attiyeh", 2),
                new Area(42, "Qatana", 2),
                new Area(43, "Artouz", 2),
                new Area(44, "Zabadani", 2),
                new Area(45, "Madaya", 2),
                new Area(46, "Serghaya", 2),
                new Area(47, "Jaramana", 2),
                new Area(48, "Sahnaya", 2),
                new Area(49, "Kafr Batna", 2),
                new Area(50, "Zamalka", 2),
                new Area(51, "Irbin", 2),
                new Area(52, "Beit Sahm", 2),
                new Area(53, "Babbila", 2),
                new Area(54, "Yalda", 2),
                new Area(55, "Al-Malihah", 2),
                new Area(56, "Khan Al-Shih", 2),
                new Area(57, "Bloudan", 2),
                new Area(58, "Rankous", 2),
                new Area(59, "Assal Al-Ward", 2),

                new Area(60, "Old City", 3),
                new Area(61, "Al-Madina Souq", 3),
                new Area(62, "Baron Hotel", 3),
                new Area(63, "Al-Jdeida", 3),

                new Area(64, "Idlib City Center", 4),
                new Area(65, "Maarat al-Numan", 4),
                new Area(66, "Tell Mardikh", 4),
                new Area(67, "Jist Al-Shoughur", 4),

                new Area(68, "Al-Bukamal", 10),
                new Area(69, "Al-Mayadin", 10)
            );
        }
    }
}