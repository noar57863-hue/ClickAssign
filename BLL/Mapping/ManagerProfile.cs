using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class ManagerProfile : Profile
    {
        public ManagerProfile()
        {
            CreateMap<Manager, ManagerDto>();
            CreateMap<ManagerPostDto, Manager>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
        }
    }
}