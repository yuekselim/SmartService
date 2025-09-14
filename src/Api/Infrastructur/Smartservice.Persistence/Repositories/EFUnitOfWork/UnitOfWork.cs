using SmartService.Application.Interfaces.EFUnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Persistence.Repositories.EFUnitOfWork
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly SmartServiceContext _context;
        public UnitOfWork(SmartServiceContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task<int> CommitAsync(CancellationToken ct)
        {
           return await _context.SaveChangesAsync(ct);
        }
    }
}
