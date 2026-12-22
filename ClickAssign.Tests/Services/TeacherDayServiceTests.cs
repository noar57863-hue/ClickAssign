using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class TeacherDayServiceTests
{
    private readonly Mock<ITeacherDayRepository> _repo = new();
    private readonly TeacherDayService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public TeacherDayServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TeacherProfile>();
        });

        _service = new TeacherDayService(_repo.Object, config.CreateMapper());
    }

    [Fact]
    public async Task GetByTeacherIdAsync_MapsDaysToDtos()
    {
        _repo.Setup(r => r.GetByTeacherIdAsync(1))
             .ReturnsAsync(new List<TeacherDay> { new() { Id = 7, DayOfWeek = DayOfWeek.Monday } });

        var result = await _service.GetByTeacherIdAsync(1);

        Assert.Equal(DayOfWeek.Monday, Assert.Single(result).DayOfWeek);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TeacherDay?)null);

        Assert.Null(await _service.GetByIdAsync(99));
    }
}
