using SmartService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Application.Interfaces.EFRepositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailNormalized(string emailNormalized, CancellationToken cancellationToken);
        Task Add(User entity, CancellationToken cancellationToken);
        Task UpdateLastLogin(Guid userId, DateTimeOffset when, CancellationToken cancellationToken);
    }
}
