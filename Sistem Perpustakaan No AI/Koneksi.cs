
using System.Data.SqlClient;

namespace Sistem_Perpustakaan_No_AI
{
    internal class Koneksi
    {
        private static readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=DB_PerpusDigital;
              Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
