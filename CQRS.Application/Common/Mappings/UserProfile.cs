using AutoMapper;
using CQRS.Application.Features.Users.Commands;
using CQRS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CQRS.Application.Common.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<CreateUserRequest, User>();
            CreateMap<UpdateUserRequest, User>().ForMember(d => d.UserGuid, opt => opt.Ignore());
        }
    }
}
