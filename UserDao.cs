using System;
using Npgsql;
using DarkTalesWebServer.Models;

namespace DarkTalesWebServer.DataAccess
{
    public class UserDao
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=darktales_db;Username=postgres;Password=admin";

        public User Authenticate(string email, string password)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id, username, email, role FROM Users WHERE email = @email AND password_hash = @pass", conn))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pass", password); 

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Email = reader.GetString(2),
                                Role = reader.GetString(3)
                            };
                        }
                    }
                }
            }
            return null; 
        }
        public bool RegisterUser(string username, string email, string password)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();

                using (var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM Users WHERE email = @email", conn))
                {
                    checkCmd.Parameters.AddWithValue("@email", email);
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0) return false; 
                }

                using (var cmd = new NpgsqlCommand("INSERT INTO Users (username, email, password_hash, role) VALUES (@username, @email, @password, 'User')", conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }
    }
}
