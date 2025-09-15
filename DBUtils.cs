using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAITAPLON

{
    internal class DBUtils
    {
        public static SqlConnection GetDBConnection()
        {
            string datasource = @"DESKTOP-GHS4EK8\HECOSODULIEU";
            string database = "QuanLyCuaHangMini";
            string username = "TrungKien";
            string password = "123";
            return DBSQLServerUtils.GetDBConnection(datasource, database, username, password);
        }
    }
}
