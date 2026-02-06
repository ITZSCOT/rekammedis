using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rekammedis
{
    internal class modul
    {
        public static SqlConnection Getconn()
        {
            string connstring =
                "Data Source=DESKTOP-ROH3951\\SQLEXPRESS;Initial Catalog=latihan_rm;Integrated security=true";
            return new SqlConnection(connstring);
        }
    }
}
