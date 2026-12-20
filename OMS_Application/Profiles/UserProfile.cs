using AutoMapper;
using OMS_Application.DTO;
using OMS_Application.Feature.Users.Commands.CreateUser;
using OMS_Domain.Entities;
using OMS_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Application.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>();               // output — GetUserById
        }
    }
}
