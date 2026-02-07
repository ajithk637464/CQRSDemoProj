using CQRS.Application.Common.Interfaces;
using CQRS.Domain;
using CQRS.Domain.Entities;
using CQRS.Infrastructure.Persistence.Scaffolded.AppDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context) 
        {
            _context = context;
        }
        public async Task<Guid> CreateUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user.UserGuid;
        }

        public bool EmailExistsAsync(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }

        public async Task<User?> GetUserByEmailandUserIdAsync(Guid userGuid, string email)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.UserGuid == userGuid && u.Email == email).FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.Where(u => u.Email == email).FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid userGuid)
        {
            return await _context.Users.Where(u => u.UserGuid == userGuid).FirstOrDefaultAsync();
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
