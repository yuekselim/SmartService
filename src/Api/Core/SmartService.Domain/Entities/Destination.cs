using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Domain.Entities
{
    public class Destination
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public  string BaseUrl { get; set; }
        public bool IsEnabled { get; set; }
        public string Note { get; set; }
        public DateTimeOffset CreatedAt { get; set; } 
        public DateTimeOffset? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } //optimistic concurrency
    }
}
