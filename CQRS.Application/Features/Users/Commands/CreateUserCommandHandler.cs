using AutoMapper;
using CQRS.Application.Common.Interfaces;
using CQRS.Domain.Entities;

//using CQRS.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Application.Features.Users.Commands
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public  CreateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var emailAlreadyExist = _userRepository.EmailExistsAsync(request.user.Email);
            if (emailAlreadyExist)
            {
                throw new Exception("Email already exists.");
            }
            var addUser = _mapper.Map<User>(request.user);
            return _userRepository.CreateUserAsync(addUser);
        }
    }
}
