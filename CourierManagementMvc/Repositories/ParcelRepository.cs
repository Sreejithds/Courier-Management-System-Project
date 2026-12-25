using CourierManagementMvc.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CourierManagementMvc.Repositories
{
    public class ParcelRepository
    {
        private readonly IConfiguration _configuration;

        public ParcelRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<Parcel>> GetAllAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                "SELECT * FROM parcels_table";

            var parcels =
                await connection.QueryAsync<Parcel>(
                    query);

            return parcels.ToList();
        }

        public async Task<Parcel> GetByIdAsync(long id)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"SELECT *
          FROM parcels_table
          WHERE Parcel_Id = @Parcel_Id";

            return await connection
                .QueryFirstOrDefaultAsync<Parcel>(
                    query,
                    new
                    {
                        Parcel_Id = id
                    });
        }

        public async Task AddAsync(Parcel parcel)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

            string query =
                @"INSERT INTO parcels_table
        (
            Branch_Id,
            Category_Id,
            Sender_Name,
            Sender_Phone,
            Sender_Address,
            Receiver_Name,
            Receiver_Phone,
            Receiver_Address,
            Receiver_City,
            Weight_Kg,
            Total_Amount,
            Description,
            Status,
            Created_At,
            Updated_At
        )
        VALUES
        (
            @Branch_Id,
            @Category_Id,
            @Sender_Name,
            @Sender_Phone,
            @Sender_Address,
            @Receiver_Name,
            @Receiver_Phone,
            @Receiver_Address,
            @Receiver_City,
            @Weight_Kg,
            @Total_Amount,
            @Description,
            'booked',
            GETDATE(),
            GETDATE()
        )";

            await connection.ExecuteAsync(
                query,
                parcel);
        }

        public async Task AssignAgentAsync(
    long parcelId,
    long agentId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"UPDATE parcels_table
          SET Assigned_Agent_Id = @Agent_Id,
              Updated_At = GETDATE()
          WHERE Parcel_Id = @Parcel_Id";

            await connection.ExecuteAsync(
                query,
                new
                {
                    Parcel_Id = parcelId,
                    Agent_Id = agentId
                });
        }

        public async Task<List<Parcel>> GetByBranchAsync(
    long branchId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
          FROM parcels_table
          WHERE Branch_Id = @Branch_Id";

            var parcels =
                await connection.QueryAsync<Parcel>(
                    query,
                    new
                    {
                        Branch_Id = branchId
                    });

            return parcels.ToList();
        }

        public async Task<List<Parcel>> GetUnassignedParcelsAsync()
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
          FROM parcels_table
          WHERE Assigned_Agent_Id IS NULL";

            var parcels =
                await connection.QueryAsync<Parcel>(
                    query);

            return parcels.ToList();
        }

        public async Task UpdateAsync(
    Parcel parcel)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"UPDATE parcels_table
          SET Receiver_Name = @Receiver_Name,
              Receiver_Phone = @Receiver_Phone,
              Receiver_Address = @Receiver_Address,
              Receiver_City = @Receiver_City,
              Weight_Kg = @Weight_Kg,
              Description = @Description,
              Updated_At = GETDATE()
          WHERE Parcel_Id = @Parcel_Id";

            await connection.ExecuteAsync(
                query,
                parcel);
        }

        public async Task DeleteAsync(
    long id)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"DELETE FROM parcels_table
          WHERE Parcel_Id = @Parcel_Id";

            await connection.ExecuteAsync(
                query,
                new
                {
                    Parcel_Id = id
                });
        }
        public async Task MarkPickupAsync(
    long parcelId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"UPDATE parcels_table
          SET Status = 'picked_up',
              Updated_At = GETDATE()
          WHERE Parcel_Id = @Parcel_Id";

            await connection.ExecuteAsync(
                query,
                new
                {
                    Parcel_Id = parcelId
                });
        }

        //agent

        public async Task<List<Parcel>> GetTodaysParcelsAsync(
    long agentId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
          FROM parcels_table
          WHERE Assigned_Agent_Id = @Agent_Id
          AND Status IN
          (
              'picked_up',
              'out_for_delivery'
          )";

            var parcels =
                await connection.QueryAsync<Parcel>(
                    query,
                    new
                    {
                        Agent_Id = agentId
                    });

            return parcels.ToList();
        }

        public async Task UpdateStatusAsync(
    long parcelId,
    string status)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"UPDATE parcels_table
          SET Status = @Status,
              Updated_At = GETDATE()
          WHERE Parcel_Id = @Parcel_Id";

            await connection.ExecuteAsync(
                query,
                new
                {
                    Parcel_Id = parcelId,
                    Status = status
                });
        }
        public async Task<List<Parcel>> GetDeliveryHistoryAsync(
    long agentId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
          FROM parcels_table
          WHERE Assigned_Agent_Id = @Agent_Id
          AND Status = 'delivered'";

            var parcels =
                await connection.QueryAsync<Parcel>(
                    query,
                    new
                    {
                        Agent_Id = agentId
                    });

            return parcels.ToList();
        }

        public async Task<List<Parcel>> GetUnassignedParcelsByBranchAsync(
    long branchId)
        {
            using SqlConnection connection =
                new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection"));

            string query =
                @"SELECT *
          FROM parcels_table
          WHERE Assigned_Agent_Id IS NULL
          AND Branch_Id = @Branch_Id";

            var parcels =
                await connection.QueryAsync<Parcel>(
                    query,
                    new
                    {
                        Branch_Id = branchId
                    });

            return parcels.ToList();
        }
    }
}