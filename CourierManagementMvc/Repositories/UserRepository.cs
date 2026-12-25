using CourierManagementMvc.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CourierManagementMvc.Repositories
{
    public class UserRepository
    {
        private readonly IConfiguration _configuration;

        public UserRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<User>> GetAllAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                "SELECT * FROM users_table";

            var users =
                await connection.QueryAsync<User>(query);

            return users.ToList();
        }

        public async Task<User> GetByIdAsync(long id)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"SELECT *
                  FROM users_table
                  WHERE Id = @Id";

            return await connection
                .QueryFirstOrDefaultAsync<User>(
                    query,
                    new { Id = id });
        }

        public async Task<User> LoginAsync(
            string email,
            string password)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"SELECT *
                  FROM users_table
                  WHERE Email = @Email
                  AND Password = @Password";

            return await connection
                .QueryFirstOrDefaultAsync<User>(
                    query,
                    new
                    {
                        Email = email,
                        Password = password
                    });
        }

        public async Task<List<User>> GetAgentsAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"SELECT *
                  FROM users_table
                  WHERE Role = 'DeliveryAgent'";

            var agents =
                await connection.QueryAsync<User>(query);

            return agents.ToList();
        }

        public async Task<List<User>> GetManagersAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"SELECT *
                  FROM users_table
                  WHERE Role = 'BranchManager'";

            var managers =
                await connection.QueryAsync<User>(query);

            return managers.ToList();
        }

        public async Task AddAsync(User user)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"INSERT INTO users_table
                (
                    Email,
                    Name,
                    Role,
                    Branch_Id,
                    Phone,
                    Is_Active,
                    Password,
                    Created_At
                )
                VALUES
                (
                    @Email,
                    @Name,
                    @Role,
                    @Branch_Id,
                    @Phone,
                    @Is_Active,
                    @Password,
                    GETDATE()
                )";

            await connection.ExecuteAsync(
                query,
                user);
        }

        public async Task UpdateAsync(User user)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"UPDATE users_table
                  SET Name = @Name,
                      Email = @Email,
                      Phone = @Phone,
                      Branch_Id = @Branch_Id,
                      Is_Active = @Is_Active
                  WHERE Id = @Id";

            await connection.ExecuteAsync(
                query,
                user);
        }

        public async Task DeleteAsync(long id)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"DELETE FROM users_table
                  WHERE Id = @Id";

            await connection.ExecuteAsync(
                query,
                new { Id = id });
        }

        public async Task<List<User>> GetAgentsByBranchAsync(
            long branchId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
                  FROM users_table
                  WHERE Role = 'DeliveryAgent'
                  AND Branch_Id = @Branch_Id";

            var agents =
                await connection.QueryAsync<User>(
                    query,
                    new
                    {
                        Branch_Id = branchId
                    });

            return agents.ToList();
        }
    }
}