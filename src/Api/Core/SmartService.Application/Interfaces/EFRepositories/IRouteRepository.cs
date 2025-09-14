
using SmartService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Quic;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Application.Interfaces.EFRepositories
{
    public interface IRouteRepository
    {
        Task<Route?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<IReadOnlyList<Route>> ListByDestinationAsync(Guid destinationId, CancellationToken ct);
        Task<bool> ExistsByPathPatternAsync(Guid destinationId, string pathPattern, CancellationToken ct);
        Task<bool> ExistsByPathPatternExceptIdAsync(Guid id, Guid destinationId, string pathPattern, CancellationToken ct);
        Task AddAsync(Route entity, CancellationToken ct);
        Task UpdateAsync(Route entity, CancellationToken ct);

    }
}
