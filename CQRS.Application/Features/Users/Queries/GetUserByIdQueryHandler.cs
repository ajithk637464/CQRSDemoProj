using CQRS.Application.Common.Interfaces;
using CQRS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Application.Features.Users.Queries
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, User?>
    {
        private readonly IApplicationDbContext _context;
        public GetUserByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users.Where(u => u.UserGuid == request.Id).FirstOrDefaultAsync();
        }
    }
}
