using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class TeacherSchoolTypeServiceTests
{
    private readonly Mock<ITeacherSchoolTypeRepository> _repo = new();
    private readonly TeacherSchoolTypeService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public TeacherSchoolTypeServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TeacherSchoolTypeProfile>();
        });

        _service = new TeacherSchoolTypeService(_repo.Object, config.CreateMapper());
    }

    [Fact]
    public async Task GetAsync_ReturnsDtoWithNames()
    {
        _repo.Setup(r => r.GetAsync(1, 2)).ReturnsAsync(new TeacherSchoolType
        {
            Teacher = new Teacher { FullName = "שרה לוי" },
            SchoolType = new SchoolType { Name = "תיכון" }
        });

        var result = await _service.GetAsync(1, 2);

        Assert.Equal("שרה לוי", result!.TeacherName);
        Assert.Equal("תיכון", result.SchoolTypeName);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmpty_WhenNoItems()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TeacherSchoolType>());

        Assert.Empty(await _service.GetAllAsync());
    }
}
