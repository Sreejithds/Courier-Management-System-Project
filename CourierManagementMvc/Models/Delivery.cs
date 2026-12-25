namespace CourierManagementMvc.Models
{
    public class Delivery
{
    public long Id { get; set; }

    public long Parcel_Id { get; set; }

    public long Agent_Id { get; set; }

    public string Epod_Photo { get; set; }

    public string Signature { get; set; }

    public DateTime Created_At { get; set; }
}
}
