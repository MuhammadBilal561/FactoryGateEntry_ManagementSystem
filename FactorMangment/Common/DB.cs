using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorMangment.Common
{
    internal class DB
    {
        public static string ConnString()
        {
            return "Server=localhost;Database=GateDB;Trusted_Connection=True;TrustServerCertificate=True;";
        }
    }
}
