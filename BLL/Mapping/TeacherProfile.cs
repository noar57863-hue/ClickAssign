using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class TeacherProfile : Profile
    {
        public TeacherProfile()
        {
            CreateMap<TeacherDay, TeacherDayDto>();
            CreateMap<TeacherDayPostDto, TeacherDay>();
            CreateMap<Teacher, TeacherDto>();
            CreateMap<TeacherPostDto, Teacher>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Image, opt => opt.Ignore());
        }
    }
}