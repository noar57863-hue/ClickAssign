using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class TeacherSubjectProfile : Profile
    {
        public TeacherSubjectProfile()
        {
            CreateMap<TeacherSubject, TeacherSubjectDto>()
                .ForMember(d => d.TeacherName,
                    o => o.MapFrom(s => s.Teacher != null ? s.Teacher.FullName : string.Empty))
                .ForMember(d => d.SubjectName,
                    o => o.MapFrom(s => s.Subject != null ? s.Subject.Name : string.Empty));

            CreateMap<TeacherSubjectPostDto, TeacherSubject>();
        }
    }
}