namespace CourierManagementMvc.Models
{
    public class Parcel
    {
        public long Parcel_Id { get; set; }

        public long Branch_Id { get; set; }

        public long Category_Id { get; set; }

        public string Sender_Name { get; set; }

        public string Sender_Phone { get; set; }

        public string Sender_Address { get; set; }

        public string Receiver_Name { get; set; }

        public string Receiver_Phone { get; set; }

        public string Receiver_Address { get; set; }

        public string Receiver_City { get; set; }

        public decimal Weight_Kg { get; set; }

        public int Total_Amount { get; set; }

        public string Description { get; set; }

        public long? Assigned_Agent_Id { get; set; }

        public string Status { get; set; }

        public DateTime Created_At { get; set; }

        public DateTime Updated_At { get; set; }
    }
}