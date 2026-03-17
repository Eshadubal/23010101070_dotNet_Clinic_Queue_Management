namespace _23010101070_dotNet.Models
{
    public class Appointment
    {
        public int id { get; set; }
        public DateTime appointmentDate { get; set; }
        public string timeSlot { get; set; }
        public string status { get; set; }
        public int patientId { get; set; }
        public int clinicId { get; set; }
        public DateTime createdAt { get; set; }
    }
}
