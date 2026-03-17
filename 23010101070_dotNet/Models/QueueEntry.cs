namespace _23010101070_dotNet.Models
{
    public class QueueEntry
    {
        public int id { get; set; }
        public int tokenNumber { get; set; }
        public string status { get; set; }
        public DateTime queueDate { get; set; }
        public int appointmentId { get; set; }

    }
}
