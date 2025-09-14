using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Domain.Entities
{
    public class RequestLog
    {
        public long Id { get; set; }
        public Guid DestinationId { get; set; }
        public string Method { get; set; }
        public string RequestPath { get; set; }
        public int StatusCode { get; set; }
        public int LatencyMs { get; set; }
        public string CorrelationId  { get; set; }
        public string? UserName { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
