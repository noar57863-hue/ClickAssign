using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;
using Match = DAL.Models.Match; // גם ב-Moq יש מחלקה בשם Match

namespace ClickAssign.Tests.Services;

public class MatchServiceTests
{
    private readonly Mock<IMatchRepository> _repo = new();
    private readonly MatchService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public MatchServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MatchProfile>();
        });

        _service = new MatchService(_repo.Object, config.CreateMapper());
    }

    [Fact]
    public async Task AddAsync_Throws_WhenMatchAlreadyExists()
    {
        _repo.Setup(r => r.GetByRequestAndTeacherAsync(1, 2)).ReturnsAsync(new Match());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(new MatchPostDto { SubstitutionRequestId = 1, TeacherId = 2 }));

        _repo.Verify(r => r.AddAsync(It.IsAny<Match>()), Times.Never);
    }

    [Fact]
    public async Task RespondAsync_SavesResponse_IgnoringCase()
    {
        var match = new Match { Id = 5 };
        _repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(match);

        var result = await _service.RespondAsync(5, new MatchRespondDto { Response = "interested" });

        Assert.Equal("Interested", result!.TeacherResponse);
        _repo.Verify(r => r.UpdateAsync(match), Times.Once);
    }

    [Fact]
    public async Task RespondAsync_Throws_WhenResponseIsInvalid()
    {
        _repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new Match { Id = 5 });

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.RespondAsync(5, new MatchRespondDto { Response = "maybe" }));
    }
}
