using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H5.DbContext
{
    public class DapperContext
    {
        public SqlConnection CreateConnection() => new SqlConnection
            ("Server=DESKTOP-J9RHBMO;Database=ShopDb;Integrated Security=True;TrustServerCertificate=True;");
    }
}
