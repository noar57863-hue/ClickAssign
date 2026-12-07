using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(d => d.UserType,
                    o => o.MapFrom(s => s is Teacher ? "Teacher" : (s is Manager ? "Manager" : "User")));
        }
    }
}