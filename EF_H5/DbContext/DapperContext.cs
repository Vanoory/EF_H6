using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H5.Data
{
    public class SqlDataContext
    {
        public SqlConnection GetConn() => new SqlConnection
            (@"Server=.\SQLEXPRESS01;Database=ShopDb;Integrated Security=True;TrustServerCertificate=True;");
    }
}
