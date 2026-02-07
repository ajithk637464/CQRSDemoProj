using AutoMapper;
using CQRS.Application.Common.Interfaces;
using CQRS.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Application.Features.Users.Commands
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Guid?>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UpdateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<Guid?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.updateUser.UserGuid);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            var sameEmailUser = await _userRepository.GetUserByEmailandUserIdAsync(request.updateUser.UserGuid, request.updateUser.Email);
            if (sameEmailUser != null && sameEmailUser?.UserGuid != request.updateUser.UserGuid)
            {
                throw new Exception("Email already exists.");
            }
            _mapper.Map(request.updateUser, user);
            await _userRepository.SaveChangesAsync();
            return user?.UserGuid;
        }
    }
}
