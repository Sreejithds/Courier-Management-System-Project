using CourierManagementMvc.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CourierManagementMvc.Repositories
{
    public class BranchRepository
    {
        private readonly IConfiguration _configuration;


    public BranchRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<Branch>> GetAllAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                "SELECT * FROM branches";

            var branches =
                await connection.QueryAsync<Branch>(query);

            return branches.ToList();
        }

        public async Task<Branch> GetByIdAsync(long id)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"SELECT *
              FROM branches
              WHERE Branch_Id = @Branch_Id";

            return await connection.QueryFirstOrDefaultAsync<Branch>(
                query,
                new { Branch_Id = id });
        }

        public async Task AddAsync(Branch branch)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"INSERT INTO branches
            (
                Name,
                City,
                Address,
                Phone,
                Email,
                Is_Active,
                Created_At,
                Updated_At
            )
            VALUES
            (
                @Name,
                @City,
                @Address,
                @Phone,
                @Email,
                @Is_Active,
                GETDATE(),
                GETDATE()
            )";

            await connection.ExecuteAsync(query, branch);
        }

        public async Task UpdateAsync(Branch branch)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"UPDATE branches
              SET Name = @Name,
                  City = @City,
                  Address = @Address,
                  Phone = @Phone,
                  Email = @Email,
                  Is_Active = @Is_Active,
                  Updated_At = GETDATE()
              WHERE Branch_Id = @Branch_Id";

            await connection.ExecuteAsync(query, branch);
        }

        public async Task DeleteAsync(long id)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"DELETE FROM branches
              WHERE Branch_Id = @Branch_Id";

            await connection.ExecuteAsync(
                query,
                new { Branch_Id = id });
        }
    }

}
