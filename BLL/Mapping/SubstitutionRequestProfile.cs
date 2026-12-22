using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class SubstitutionRequestProfile : Profile
    {
        public SubstitutionRequestProfile()
        {
            CreateMap<SubstitutionRequest, SubstitutionRequestDto>()
                .ForMember(d => d.SchoolName,
                    o => o.MapFrom(s => s.School != null ? s.School.Name : string.Empty))
                .ForMember(d => d.SubjectName,
                    o => o.MapFrom(s => s.Subject != null ? s.Subject.Name : string.Empty));

            CreateMap<SubstitutionRequestPostDto, SubstitutionRequest>();
        }
    }
}