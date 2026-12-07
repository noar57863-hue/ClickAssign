using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class MatchProfile : Profile
    {
        public MatchProfile()
        {
            CreateMap<Match, MatchDto>()
                .ForMember(d => d.TeacherName,
                    o => o.MapFrom(s => s.Teacher != null ? s.Teacher.FullName : string.Empty))
                .ForMember(d => d.TeacherResponse,
                    o => o.MapFrom(s => s.TeacherResponse.HasValue ? s.TeacherResponse.Value.ToString() : null));

            CreateMap<MatchPostDto, Match>();
        }
    }
}