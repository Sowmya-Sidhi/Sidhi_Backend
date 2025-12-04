using AutoMapper;
using SidhiApi.DTOs;
using SidhiApi.Models;

namespace SidhiApi.Mappings
{
    public class AuthMappingProfile:Profile
    {
        public AuthMappingProfile()
        {
            // Map User → LoginResponseDto
            CreateMap<User, DTOs.Auth.LoginResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.Token, opt => opt.Ignore());
        }
    }
}
