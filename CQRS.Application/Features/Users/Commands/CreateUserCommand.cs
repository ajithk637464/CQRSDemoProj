using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Application.Features.Users.Commands
{
    public record CreateUserCommand(CreateUserRequest user) : IRequest<Guid>;
}
