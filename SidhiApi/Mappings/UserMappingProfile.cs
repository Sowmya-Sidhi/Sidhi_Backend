using AutoMapper;
using SidhiApi.DTOs;
using SidhiApi.DTOs.User;
using SidhiApi.Models;

namespace SidhiApi.Mappings
{
    public class UserMappingProfile:Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserDto>();
        }

    }
}
