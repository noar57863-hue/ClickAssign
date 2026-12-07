using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class TeacherSchoolTypeProfile : Profile
    {
        public TeacherSchoolTypeProfile()
        {
            CreateMap<TeacherSchoolType, TeacherSchoolTypeDto>()
                .ForMember(d => d.TeacherName,
                    o => o.MapFrom(s => s.Teacher != null ? s.Teacher.FullName : string.Empty))
                .ForMember(d => d.SchoolTypeName,
                    o => o.MapFrom(s => s.SchoolType != null ? s.SchoolType.Name : string.Empty));

            CreateMap<TeacherSchoolTypePostDto, TeacherSchoolType>();
        }
    }
}