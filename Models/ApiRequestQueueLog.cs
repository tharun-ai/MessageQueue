namespace MessageQueue.Models
{
    public class ApiRequestQueueLog
    {
        public long Id { get; set; }

        public long RequestId { get; set; }

        public string ActionType { get; set; } = null!; // INSERT / UPDATE

        public string RequestType { get; set; }
        public int? OldStatus { get; set; }
        public int CurrentStatus { get; set; }

        public string HttpMethod { get; set; } = null!;
        public int? ResponseCode { get; set; }

        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
    }
}