using AutoMapper;
using IntroToWebApi_E.DTOs;
using IntroToWebApi_E.Model;

namespace IntroToWebApi_E.Mapper
{
    public class ProgramMapper: Profile
    {
        public ProgramMapper()
        {
            CreateMap<User, UserDto>();
            CreateMap<User, UpdateUserDto>();

            CreateMap<UserProfile, ProfileDto>();
        }
    }
}
