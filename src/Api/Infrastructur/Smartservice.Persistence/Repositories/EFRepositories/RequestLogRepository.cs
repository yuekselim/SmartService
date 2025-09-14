using Microsoft.EntityFrameworkCore;
using SmartService.Application.Interfaces.EFRepositories;
using SmartService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Persistence.Repositories.EFRepositories
{
    public class RequestLogRepository : IRequestLogRepository
    {
        private readonly SmartServiceContext _context;
        protected DbSet<RequestLog> Entities => _context.Set<RequestLog>();
        public RequestLogRepository(SmartServiceContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task<int> CountErrorsAsync(Guid? destinationId, DateTimeOffset since, CancellationToken ct)
        {
            return await Entities
             .AsNoTracking()
             .Where(rl => (!destinationId.HasValue || rl.DestinationId == destinationId)
                          && rl.StatusCode >= 500
                          && rl.CreatedAt >= since)
             .CountAsync(ct);
        }

        public async Task<IReadOnlyList<RequestLog>> ListRecentAsync(Guid? destinationId, int take, CancellationToken ct)
        {
            var query = Entities.AsNoTracking()
           .Where(rl => !destinationId.HasValue || rl.DestinationId == destinationId)
           .OrderByDescending(rl => rl.CreatedAt)
           .Take(take);

            return await query.ToListAsync(ct);
        }

        public async Task WriteAsync(RequestLog requestLog, CancellationToken ct)
        {
           await Entities.AddAsync(requestLog, ct);
        }
    }
}
