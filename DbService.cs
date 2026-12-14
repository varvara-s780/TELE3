using Microsoft.Data.SqlClient;
using System.Data;

namespace TELE3.API
{
    public class DbService
    {
        private readonly string _connString = "data source=stud-mssql.sttec.yar.ru,38325;persist security info=True;user id=user44_db;password=user44;encrypt=True;trustservercertificate=True;";

        public DataTable Select(string query, params SqlParameter[] ps)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(query, conn);
            if (ps != null) cmd.Parameters.AddRange(ps);
            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public int Execute(string query, params SqlParameter[] ps)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(query, conn);
            if (ps != null) cmd.Parameters.AddRange(ps);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}