using Npgsql;
using System.Data;

namespace junpro_responsi1
{
    public class DatabaseHelper
    {
        private static string connectionString = "Host=localhost;Port=5434;Username=postgres;Password=bimo110306;Database=junpro_responsi1";
        public static DataTable ExecuteQuery(string query, params NpgsqlParameter[] Parameters)
        {
            DataTable dt = new DataTable();
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(query, conn);
            if (Parameters != null) cmd.Parameters.AddRange(Parameters);

            using var adapter = new NpgsqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonquery(string query, params NpgsqlParameter[] Parameters)
        {
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(query, conn);
            if (Parameters != null) cmd.Parameters.AddRange(Parameters);
            return cmd.ExecuteNonQuery();
        } 

    }
}