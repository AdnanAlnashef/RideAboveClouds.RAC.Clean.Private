using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Domain.Exceptions
{
    internal class NullException: Exception
    {
        public NullException(string m):base($"{m}cannot be null")
        {
            
        }
    }
}
