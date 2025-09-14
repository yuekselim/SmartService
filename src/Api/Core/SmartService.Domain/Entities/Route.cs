using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Domain.Entities
{
    public class Route
    {
        public Guid Id { get; set; }
        public Guid DestinationId { get; set; }
        public string PathPattern { get; set; }
        public string HttpMethods { get; set; }
        public bool IsEnabled { get; set; }
        public int OrderNo { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
