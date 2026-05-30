using System;
using System.Collections.Generic;

namespace PR_5.Models
{
    public class UserRepository
    {
        private readonly string _connectionString =
            "Host=localhost;Port=5432;Database=atelier_db;Username=postgres;Password=1011";

        public void AddUser(User user)
        {
            string sql = @"INSERT INTO users (login, password_hash, role, client_id, employee_id)
                           VALUES (@login, @password_hash, @role, @client_id, @employee_id)";

            using (var conn = new Npgsql.NpgsqlConnection(_connectionString))
            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", user.Login);
                cmd.Parameters.AddWithValue("@password_hash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@role", user.Role ?? "Менеджер");
                cmd.Parameters.AddWithValue("@client_id",
                    user.ClientId.HasValue ? (object)user.ClientId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@employee_id",
                    user.EmployeeId.HasValue ? (object)user.EmployeeId.Value : DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool LoginExists(string login)
        {
            string sql = "SELECT COUNT(1) FROM users WHERE login = @login";

            using (var conn = new Npgsql.NpgsqlConnection(_connectionString))
            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public Dictionary<int, string> GetAllEmployees()
        {
            var result = new Dictionary<int, string>();
            string sql = "SELECT id, last_name || ' ' || first_name FROM employees";

            using (var conn = new Npgsql.NpgsqlConnection(_connectionString))
            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        result.Add(reader.GetInt32(0), reader.GetString(1));
            }
            return result;
        }

        public Dictionary<int, string> GetAllClients()
        {
            var result = new Dictionary<int, string>();
            string sql = "SELECT id, last_name || ' ' || first_name FROM clients";

            using (var conn = new Npgsql.NpgsqlConnection(_connectionString))
            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        result.Add(reader.GetInt32(0), reader.GetString(1));
            }
            return result;
        }

        // Добавление без привязки к client/employee (для WPF формы)
        public void AddUserSimple(User user)
        {
            string sql = @"INSERT INTO users (login, password_hash, role)
                   VALUES (@login, @password_hash, @role)";

            using (var conn = new Npgsql.NpgsqlConnection(_connectionString))
            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", user.Login);
                cmd.Parameters.AddWithValue("@password_hash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@role", user.Role ?? "Менеджер");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Проверка логина и пароля при входе
        public bool CheckCredentials(string login, string passwordHash)
        {
            string sql = "SELECT COUNT(1) FROM users WHERE login = @login AND password_hash = @hash";

            using (var conn = new Npgsql.NpgsqlConnection(_connectionString))
            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", passwordHash);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public string GetUserRole(string login, string passwordHash)
        {
            string sql = "SELECT role FROM users WHERE login = @login AND password_hash = @hash";

            using (var conn = new Npgsql.NpgsqlConnection(_connectionString))
            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", passwordHash);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }
    }
}