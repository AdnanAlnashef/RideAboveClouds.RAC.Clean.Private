using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDtos;

namespace RideAboveClouds.RAC.Application.DTOs.AreaDtos
{
    public class AreaDto
    {
        public string Name { get; set; }
        public int GovernorateId { get; set; }
        public GovernorateDto Governorate { get; set; }
    }
}
