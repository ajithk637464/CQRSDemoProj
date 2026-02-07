//using CQRS.Domain.Entities;
using CQRS.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Application.Features.Users.Queries
{
    public record GetUserByIdQuery(Guid Id) : IRequest<User>;
}
