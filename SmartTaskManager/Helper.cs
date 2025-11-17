using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager
{
    public static class Helper
    {
        public static int IdConter = 1000;

        public static int GenerateId()
        {
            return IdConter++;
        }
    }
}
