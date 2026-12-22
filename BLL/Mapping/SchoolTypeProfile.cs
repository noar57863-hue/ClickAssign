using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class SchoolTypeProfile : Profile
    {
        public SchoolTypeProfile()
        {
            CreateMap<SchoolType, SchoolTypeDto>();
            CreateMap<SchoolTypePostDto, SchoolType>();
        }
    }
}
