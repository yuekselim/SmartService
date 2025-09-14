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
    public sealed class RouteRepository : IRouteRepository
    {
        private readonly SmartServiceContext _context;
        protected DbSet<Route> Entities => _context.Set<Route>();
        public RouteRepository(SmartServiceContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task AddAsync(Route entity, CancellationToken ct)
        {
           await Entities.AddAsync(entity, ct);
        }

        public async Task<bool> ExistsByPathPatternAsync(Guid destinationId, string pathPattern, CancellationToken ct)
        {
           return await Entities.AnyAsync(r => r.DestinationId == destinationId && r.PathPattern == pathPattern, ct);
        }

        public async Task<bool> ExistsByPathPatternExceptIdAsync(Guid id, Guid destinationId, string pathPattern, CancellationToken ct)
        {
           return await Entities.AnyAsync(r => r.Id != id && r.DestinationId == destinationId && r.PathPattern == pathPattern, ct);
        }

        public Task<Route?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return Entities.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, ct);
        }

        public async Task<IReadOnlyList<Route>> ListByDestinationAsync(Guid destinationId, CancellationToken ct)
        {
           var routes = Entities
                .AsNoTracking()
                .Where(r => r.DestinationId == destinationId)
                .OrderBy(r => r.OrderNo).ThenBy(r=>r.PathPattern);
            return  await routes.ToListAsync(ct);
        }

        public Task UpdateAsync(Route entity, CancellationToken ct)
        {
            Entities.Attach(entity);
            Entities.Update(entity);
            Entities.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
            return Task.CompletedTask;
        }
    }
}
