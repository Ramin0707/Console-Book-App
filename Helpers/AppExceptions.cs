using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Helpers
{
    internal class AppExceptions:Exception
    {
        public AppExceptions(string msg):base(msg)
        {
            
        }
    }
}
