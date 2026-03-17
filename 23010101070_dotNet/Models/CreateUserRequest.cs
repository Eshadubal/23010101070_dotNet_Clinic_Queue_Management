namespace _23010101070_dotNet.Models
{
    public class CreateUserRequest
    {
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string role { get; set; } // admin / doctor / receptionist/patient
    }
}
