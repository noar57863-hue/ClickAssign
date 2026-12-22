using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class LessonScheduleProfile : Profile
    {
        public LessonScheduleProfile()
        {
            CreateMap<LessonSchedule, LessonScheduleDto>()
                .ForMember(d => d.ActualTeacherName,
                    o => o.MapFrom(s => s.ActualTeacher != null ? s.ActualTeacher.FullName : null));

            CreateMap<LessonSchedulePostDto, LessonSchedule>();
        }
    }
}