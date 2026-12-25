namespace CourierManagementMvc.Models
{
    public class ParcelEvent
    {
        public long Id { get; set; }

        public long Parcel_Id { get; set; }

        public string Status { get; set; }

        public long Changed_By_Id { get; set; }

        public string Note { get; set; }

        public DateTime Timestamp { get; set; }
    }
}