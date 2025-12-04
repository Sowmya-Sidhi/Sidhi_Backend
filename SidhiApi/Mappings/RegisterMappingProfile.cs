using AutoMapper;
using SidhiApi.DTOs;
using SidhiApi.DTOs.Auth;
using SidhiApi.Models;
namespace SidhiApi.Mappings
{
    public class RegisterMappingProfile :Profile
    {
        public RegisterMappingProfile()
        {
            // Map RegisterRequestDto → User
            CreateMap<RegisterRequestDto, User>().ForMember(dest => dest.Password, opt => opt.Ignore());
            // Password is ignored because we'll hash it manually
        }

    }
}
