using SmartService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Application.Interfaces.EFRepositories
{
    public interface IDestinationRepository
    {
        Task<Destination?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<Destination?> GetByNameAsync(string name, CancellationToken ct);
        Task<bool> ExistsByName(string name, CancellationToken ct);
        Task AddAsync(Destination entity, CancellationToken ct);
        Task UpdateAsync(Destination entity, CancellationToken ct);
        Task<IReadOnlyList<Destination>> ListAsync(int page, int pageSize, CancellationToken ct);
        Task<bool> ExistsByNameExceptId(string name, Guid excludeId, CancellationToken ct);
    }
}
