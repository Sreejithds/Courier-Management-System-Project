using CourierManagementMvc.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CourierManagementMvc.Repositories
{
    public class EpodRepository
    {
        private readonly IConfiguration _configuration;

        public EpodRepository(
            IConfiguration configuration)
        {
            _configuration =
                configuration;
        }

        public async Task AddAsync(
            Epod epod)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"INSERT INTO epod_table
                  (
                    Parcel_Id,
                    Proof_File,
                    Uploaded_By,
                    Uploaded_At
                  )
                  VALUES
                  (
                    @Parcel_Id,
                    @Proof_File,
                    @Uploaded_By,
                    GETDATE()
                  )";

            await connection.ExecuteAsync(
                query,
                epod);
        }

        public async Task<List<Epod>> GetAllAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
                  FROM epod_table";

            var result =
                await connection.QueryAsync<Epod>(
                    query);

            return result.ToList();
        }

        public async Task<Epod> GetByParcelIdAsync(
            long parcelId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT TOP 1 *
                  FROM epod_table
                  WHERE Parcel_Id = @Parcel_Id";

            return await connection
                .QueryFirstOrDefaultAsync<Epod>(
                    query,
                    new
                    {
                        Parcel_Id = parcelId
                    });
        }

        public async Task<List<Epod>> GetByBranchAsync(
            long branchId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT e.*
                  FROM epod_table e
                  INNER JOIN parcels_table p
                        ON e.Parcel_Id = p.Parcel_Id
                  WHERE p.Branch_Id = @Branch_Id";

            var result =
                await connection.QueryAsync<Epod>(
                    query,
                    new
                    {
                        Branch_Id = branchId
                    });

            return result.ToList();
        }
    }
}