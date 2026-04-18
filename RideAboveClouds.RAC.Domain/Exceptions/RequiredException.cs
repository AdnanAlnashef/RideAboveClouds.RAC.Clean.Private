using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Domain.Exceptions
{
    internal class RequiredException:Exception
    {
        public RequiredException(string m):base($"Required{m}")
        {
            
        }

    }
}
