using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class SubstitutionRequestServiceTests
{
    private readonly Mock<ISubstitutionRequestRepository> _repo = new();
    private readonly Mock<ISchoolRepository> _schools = new();
    private readonly Mock<ISubjectRepository> _subjects = new();
    private readonly SubstitutionRequestService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public SubstitutionRequestServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SubstitutionRequestProfile>();
        });

        _service = new SubstitutionRequestService(_repo.Object, _schools.Object, _subjects.Object, config.CreateMapper());
    }

    private static SubstitutionRequestPostDto ValidDto() => new()
    {
        SchoolId = 1,
        SubjectId = 2,
        StartDate = new DateOnly(2027, 1, 1),
        EndDate = new DateOnly(2027, 1, 31),
        OfferedHourlyRate = 100
    };

    private void SetupExistingSchoolAndSubject()
    {
        _schools.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new School { Id = 1 });
        _subjects.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Subject { Id = 2 });
    }

    [Fact]
    public async Task AddAsync_SavesPendingRequest_WhenValid()
    {
        SetupExistingSchoolAndSubject();
        _repo.Setup(r => r.AddAsync(It.IsAny<SubstitutionRequest>()))
             .ReturnsAsync((SubstitutionRequest r) => r);

        var result = await _service.AddAsync(ValidDto());

        Assert.Equal("Pending", result.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task AddAsync_Throws_WhenHourlyRateIsNotPositive(int rate)
    {
        SetupExistingSchoolAndSubject();
        var dto = ValidDto();
        dto.OfferedHourlyRate = rate;

        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddAsync(dto));

        _repo.Verify(r => r.AddAsync(It.IsAny<SubstitutionRequest>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenEndDateIsBeforeStartDate()
    {
        SetupExistingSchoolAndSubject();
        var dto = ValidDto();
        dto.EndDate = dto.StartDate.AddDays(-1);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddAsync(dto));
    }

    [Fact]
    public async Task UpdateStatusAsync_Throws_WhenStatusIsInvalid()
    {
        _repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new SubstitutionRequest { Id = 5 });

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateStatusAsync(5, new SubstitutionRequestStatusDto { Status = "Unknown" }));

        _repo.Verify(r => r.UpdateAsync(It.IsAny<SubstitutionRequest>()), Times.Never);
    }
}
