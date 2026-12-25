namespace CourierManagementMvc.Models
{
    public class Epod
    {
        public long Epod_Id { get; set; }

        public long Parcel_Id { get; set; }

        public string Proof_File { get; set; }

        public long Uploaded_By { get; set; }

        public DateTime Uploaded_At { get; set; }
    }
}