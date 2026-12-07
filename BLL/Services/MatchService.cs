using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class MatchService : IMatchService
    {
        private readonly IMatchRepository _repository;
        private readonly IMapper _mapper;

        public MatchService(IMatchRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<MatchDto?> GetByIdAsync(int id)
        {
            var match = await _repository.GetByIdAsync(id);
            return _mapper.Map<MatchDto?>(match);
        }

        public async Task<List<MatchDto>> GetAllAsync()
        {
            var matches = await _repository.GetAllAsync();
            return _mapper.Map<List<MatchDto>>(matches);
        }

        public async Task<List<MatchDto>> GetByRequestIdAsync(int requestId)
        {
            var matches = await _repository.GetByRequestIdAsync(requestId);
            return _mapper.Map<List<MatchDto>>(matches);
        }

        public async Task<List<MatchDto>> GetByTeacherIdAsync(int teacherId)
        {
            var matches = await _repository.GetByTeacherIdAsync(teacherId);
            return _mapper.Map<List<MatchDto>>(matches);
        }

        public async Task<MatchDto> AddAsync(MatchPostDto dto)
        {
            var existing = await _repository.GetByRequestAndTeacherAsync(dto.SubstitutionRequestId, dto.TeacherId);
            if (existing != null)
                throw new InvalidOperationException("כבר קיימת התאמה בין המורה לבקשה הזו");

            var match = _mapper.Map<Match>(dto);
            var added = await _repository.AddAsync(match);
            return _mapper.Map<MatchDto>(added);
        }

        public async Task<MatchDto?> RespondAsync(int id, MatchRespondDto dto)
        {
            var match = await _repository.GetByIdAsync(id);
            if (match == null)
                return null;

            if (!Enum.TryParse<MatchResponse>(dto.Response, true, out var response)
                || !Enum.IsDefined(typeof(MatchResponse), response))
            {
                throw new ArgumentException("התגובה חייבת להיות Interested או NotInterested");
            }

            match.TeacherResponse = response;
            await _repository.UpdateAsync(match);
            return _mapper.Map<MatchDto>(match);
        }
    }
}