using AutoMapper;
using UserService.Core.DTO;
using UserService.Core.Entities;

namespace UserService.Core.Mappers;

public class RegisterRequestMappingProfile : Profile
{
    public RegisterRequestMappingProfile()
    {
        CreateMap<RegisterRequest, ApplicationUser>()
            .ForMember(dest => dest.Email, src => src.MapFrom(src => src.Email))
            .ForMember(dest => dest.Gender, src => src.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.Password, src => src.MapFrom(src => src.Password))
            .ForMember(dest => dest.PersonName, src => src.MapFrom(src => src.PersonName));
    }
    
}
