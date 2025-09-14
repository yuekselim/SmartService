using SmartService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Application.Interfaces.EFRepositories
{
    public interface IRequestLogRepository
    {
        Task WriteAsync(RequestLog requestLog, CancellationToken ct);
        Task<IReadOnlyList<RequestLog>> ListRecentAsync(Guid? destinationId, int take, CancellationToken ct);
        Task<int> CountErrorsAsync(Guid? destinationId, DateTimeOffset since, CancellationToken ct);

    }
}
