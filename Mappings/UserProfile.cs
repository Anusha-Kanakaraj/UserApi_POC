using AutoMapper;
using UserApi.DTOs;
using UserApi.Models;

namespace UserApi.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<CreateUserDto, User>();

            CreateMap<UpdateUserDto,User>();
        }
    }
}