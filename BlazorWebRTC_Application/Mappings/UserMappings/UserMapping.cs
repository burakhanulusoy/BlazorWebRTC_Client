using AutoMapper;
using BlazorWebRTC_Application.Features.Commands.UserCommands;
using BlazorWebRTC_Domain.Entities;

namespace BlazorWebRTC_Application.Mappings.UserMappings
{
    public class UserMapping : Profile
    {
        public UserMapping()
        {
            CreateMap<RegisterUserCommand, AppUser>()
           .ForMember(d => d.ProfileUrl, o => o.Ignore());




        }
    }
}
