using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Data.SqlClient;
using OnlineKiosk_Logic.Data;
using OnlineKiosk_Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineKiosk_DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(IConfiguration configuration, ILogger<UserRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration), "Connection string is missing in configuration.");
            _logger = logger;
        }

        public void Register(User user)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();
                var query = "INSERT INTO [dbo].[Users] (name, email, passwordHash, role) VALUES (@name, @email, @passwordHash, @role)";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", user.Name);
                command.Parameters.AddWithValue("@email", user.Email);
                command.Parameters.AddWithValue("@passwordHash", user.Password);
                command.Parameters.AddWithValue("@role", user.Role);
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("An error occurred while registering the user in the database.", ex);
            }
        }

        public bool ExistsByEmail(string email)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                var query = "SELECT COUNT(*) FROM [dbo].[Users] WHERE email = @email";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@email", email);

                int count = (int)command.ExecuteScalar();
                return count > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("An error occurred while checking if the user exists in the database.", ex);
            }
        }

        public User? Login(string email, string password)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                var query = "SELECT * FROM [dbo].[Users] WHERE email = @email AND passwordHash = @passwordHash";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@passwordHash", password);

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new User(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader["Name"].ToString() ?? string.Empty,
                        reader["Email"].ToString() ?? string.Empty,
                        reader["PasswordHash"].ToString() ?? string.Empty,
                        (Role)reader.GetInt32(reader.GetOrdinal("Role"))
                    );
                }

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw new Exception("An error occurred while logging in.", ex);
            }
        }
    }
}
