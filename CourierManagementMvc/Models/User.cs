namespace CourierManagementMvc.Models
{
    public class User
    {
        public long Id { get; set; }

        public string Email { get; set; }

        public string Name { get; set; }

        public string Role { get; set; }

        public long? Branch_Id { get; set; }

        public string Phone { get; set; }

        public bool Is_Active { get; set; }

        public string Password { get; set; }

        public DateTime Created_At { get; set; }
    }
}