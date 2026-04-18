using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Domain.Exceptions
{
    internal class NotMatchException:Exception
    {
        public NotMatchException(string m,string s):base($"{m}does not match{s}entity.")
        {
            
        }
    }
}
