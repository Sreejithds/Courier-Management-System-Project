using CourierManagementMvc.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CourierManagementMvc.Repositories
{
    public class ParcelEventRepository
    {
        private readonly IConfiguration _configuration;

        public ParcelEventRepository(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task AddEventAsync(
            ParcelEvent parcelEvent)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"INSERT INTO parcel_events
                  (
                    Parcel_Id,
                    Status,
                    Changed_By_Id,
                    Note,
                    Timestamp
                  )
                  VALUES
                  (
                    @Parcel_Id,
                    @Status,
                    @Changed_By_Id,
                    @Note,
                    GETDATE()
                  )";

            await connection.ExecuteAsync(
                query,
                parcelEvent);
        }

        public async Task<List<ParcelEvent>> GetAllAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
                  FROM parcel_events
                  ORDER BY Timestamp DESC";

            var result =
                await connection.QueryAsync<ParcelEvent>(
                    query);

            return result.ToList();
        }

        public async Task<List<ParcelEvent>> GetByParcelAsync(
            long parcelId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
                  FROM parcel_events
                  WHERE Parcel_Id = @Parcel_Id
                  ORDER BY Timestamp DESC";

            var result =
                await connection.QueryAsync<ParcelEvent>(
                    query,
                    new
                    {
                        Parcel_Id = parcelId
                    });

            return result.ToList();
        }
    }
}