using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MessageQueue.Models
{
    public class ApiRequestQueue
    {
        public long Id { get; set; }

        // REQUEST
        public string HttpMethod { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string? Headers { get; set; }
        public string? Body { get; set; }

        // QUEUE STATE
        public int Status { get; set; } = 0;   // 0=Pending, 1=Success, 2=Failed
        public int RetryCount { get; set; } = 0;

        // RESPONSE
        public int? ResponseStatusCode { get; set; } // 200, 400, 500 etc
        public string? ResponseBody { get; set; }

        // AUDIT
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string RequestType { get; set; }
    }
}
