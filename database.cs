using Microsoft.Data.Sqlite;
using System.Data;

namespace CafeReservation
{
    public static class Database
    {
        private static readonly string ConnectionString =
            "Data Source=cafe_reservation.sqlite";

        public static DataTable ExecuteQuery(string sql,
            Dictionary<string, object?>? parameters = null)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            AddParameters(command, parameters);
            using var reader = command.ExecuteReader();

            var table = new DataTable();
            for (int i = 0; i < reader.FieldCount; i++)
                table.Columns.Add(reader.GetName(i), typeof(object));
            while (reader.Read())
            {
                var values = new object[reader.FieldCount];
                for (int i = 0; i < reader.FieldCount; i++)
                    values[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                table.Rows.Add(values);
            }
            return table;
        }

        public static int ExecuteNonQuery(string sql,
            Dictionary<string, object?>? parameters = null)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            AddParameters(command, parameters);
            return command.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql,
            Dictionary<string, object?>? parameters = null)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            AddParameters(command, parameters);
            return command.ExecuteScalar();
        }

        public static long ExecuteInsert(string sql,
            Dictionary<string, object?>? parameters = null)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql + "; SELECT last_insert_rowid();";
            AddParameters(command, parameters);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public static void LogAction(int? userId, string action, string objectName)
        {
            ExecuteNonQuery(
                "INSERT INTO audit_log (user_id, action, object_name) VALUES (@u, @a, @o)",
                new Dictionary<string, object?>
                {
                    { "@u", userId },
                    { "@a", action },
                    { "@o", objectName }
                });
        }

        private static void AddParameters(SqliteCommand command,
            Dictionary<string, object?>? parameters)
        {
            if (parameters == null) return;
            foreach (var p in parameters)
                command.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
        }
    }
}