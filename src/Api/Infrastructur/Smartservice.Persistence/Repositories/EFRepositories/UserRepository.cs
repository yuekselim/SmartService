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
    public sealed class UserRepository : IUserRepository
    {
        private readonly SmartServiceContext _context;
        protected DbSet<User> Entities => _context.Set<User>();
        public UserRepository(SmartServiceContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task Add(User entity, CancellationToken cancellationToken)
        {
            await Entities.AddAsync(entity, cancellationToken);
        }

        public async Task<User?> GetByEmailNormalized(string emailNormalized, CancellationToken cancellationToken)
        {
            return await Entities.AsNoTracking().SingleOrDefaultAsync(u => u.EmailNormalized == emailNormalized, cancellationToken);
        }

        public async Task UpdateLastLogin(Guid userId, DateTimeOffset when, CancellationToken cancellationToken)
        {
            await Entities
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.LastLoginAt, when), cancellationToken);
        }
    }
}
