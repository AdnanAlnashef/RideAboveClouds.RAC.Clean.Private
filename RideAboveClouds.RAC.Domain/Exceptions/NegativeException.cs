using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Domain.Exceptions
{
    internal class NegativeException:Exception
    {
        public NegativeException(string m):base($"{m}must be greater than 0.")
        {
            
        }

    }
}
