using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Application.Interfaces.EFUnitOfWork
{
    public interface IUnitOfWork
    {
        Task<int> CommitAsync(CancellationToken ct);

    }
}
