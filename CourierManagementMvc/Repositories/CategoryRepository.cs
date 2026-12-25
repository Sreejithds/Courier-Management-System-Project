using CourierManagementMvc.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CourierManagementMvc.Repositories
{
    public class CategoryRepository
    {
        private readonly IConfiguration _configuration;

        public CategoryRepository(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection");

            using SqlConnection connection =
                new SqlConnection(connectionString);

            string query =
                "SELECT * FROM categories";

            var categories =
                await connection.QueryAsync<Category>(
                    query);

            return categories.ToList();
        }

        public async Task<Category> GetByIdAsync(
            long id)
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection");

            using SqlConnection connection =
                new SqlConnection(connectionString);

            string query =
                @"SELECT *
                  FROM categories
                  WHERE Category_Id = @Category_Id";

            return await connection
                .QueryFirstOrDefaultAsync<Category>(
                    query,
                    new
                    {
                        Category_Id = id
                    });
        }

        public async Task AddAsync(
            Category category)
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection");

            using SqlConnection connection =
                new SqlConnection(connectionString);

            string query =
                @"INSERT INTO categories
                  (
                      Name,
                      Price_Kg
                  )
                  VALUES
                  (
                      @Name,
                      @Price_Kg
                  )";

            await connection.ExecuteAsync(
                query,
                category);
        }

        public async Task UpdateAsync(
            Category category)
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection");

            using SqlConnection connection =
                new SqlConnection(connectionString);

            string query =
                @"UPDATE categories
                  SET Name = @Name,
                      Price_Kg = @Price_Kg
                  WHERE Category_Id = @Category_Id";

            await connection.ExecuteAsync(
                query,
                category);
        }

        public async Task DeleteAsync(
            long id)
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection");

            using SqlConnection connection =
                new SqlConnection(connectionString);

            string query =
                @"DELETE FROM categories
                  WHERE Category_Id = @Category_Id";

            await connection.ExecuteAsync(
                query,
                new
                {
                    Category_Id = id
                });
        }
    }
}