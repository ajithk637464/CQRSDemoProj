using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Application.Features.Users.Commands
{
    public class UpdateUserRequest
    {
        public Guid UserGuid { get; set; }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public DateTime? DateOfBirth { get; set; }
    }
}
