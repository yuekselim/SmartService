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
    public sealed class DestinationRepository : IDestinationRepository
    {
        private readonly SmartServiceContext _context;
        protected DbSet<Destination> Entities => _context.Set<Destination>();
        public DestinationRepository(SmartServiceContext dbContext)
        {
            _context = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }
        public async Task AddAsync(Destination entity, CancellationToken ct)
        {
            ArgumentNullException.ThrowIfNull(entity);
            await _context.AddAsync(entity, ct);
        }

        public Task<bool> ExistsByName(string name, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));
            return Entities.AnyAsync(d => d.Name == name, ct);
        }

        public Task<bool> ExistsByNameExceptId(string name, Guid excludeId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name) )
                throw new ArgumentException(nameof(name));
            if (excludeId == Guid.Empty)
                throw new ArgumentException(nameof(excludeId));
            return Entities.AnyAsync(d => d.Name == name && d.Id != excludeId, ct);
        }

        public async Task<Destination?> GetByIdAsync(Guid id, CancellationToken ct)
        {

            return await Entities.AsNoTracking().SingleOrDefaultAsync(d => d.Id == id, ct);
        }

        public async Task<Destination?> GetByNameAsync(string name, CancellationToken ct)
        {
            return await Entities.AsNoTracking().SingleOrDefaultAsync(d => d.Name == name, ct);
        }

        public async Task<IReadOnlyList<Destination>> ListAsync(int page, int pageSize, CancellationToken ct)
        {
            var destinations = await Entities
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
            return destinations;
        }

        public Task UpdateAsync(Destination entity, CancellationToken ct)
        {
            Entities.Attach(entity);
            var entry = Entities.Entry(entity);
            entry.Property(x => x.CreatedAt).IsModified = false;
            entry.State = EntityState.Modified; 
            return Task.CompletedTask;


        }
    }
}
