using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class SubjectProfile : Profile
    {
        public SubjectProfile()
        {
            CreateMap<Subject, SubjectDto>();
            CreateMap<SubjectPostDto, Subject>();
        }
    }
}