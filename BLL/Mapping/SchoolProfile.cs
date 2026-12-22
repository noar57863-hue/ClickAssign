using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class SchoolProfile : Profile
    {
        public SchoolProfile()
        {
            CreateMap<School, SchoolDto>()
                .ForMember(d => d.SchoolTypeName,
                    o => o.MapFrom(s => s.SchoolType != null ? s.SchoolType.Name : string.Empty))
                .ForMember(d => d.ManagerName,
                    o => o.MapFrom(s => s.Manager != null ? s.Manager.FullName : string.Empty));

            CreateMap<SchoolPostDto, School>();
        }
    }
}