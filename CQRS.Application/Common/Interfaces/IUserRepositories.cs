//using CQRS.Domain.Entities;
using CQRS.Application.Features.Users.Commands;
using CQRS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Application.Common.Interfaces
{
    public interface IUserRepository
    {
        Task<Guid> CreateUserAsync(User user);
        Task<User?> GetUserByIdAsync(Guid userGuid);
        Task<User?> GetUserByEmailandUserIdAsync(Guid userGuid, string email);
        Task<User?> GetUserByEmailAsync(string email);
        bool EmailExistsAsync(string email);
        Task SaveChangesAsync();
    }
}
    