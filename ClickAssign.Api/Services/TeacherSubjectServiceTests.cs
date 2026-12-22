using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class TeacherSubjectServiceTests
{
    private readonly Mock<ITeacherSubjectRepository> _repo = new();
    private readonly TeacherSubjectService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public TeacherSubjectServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TeacherSubjectProfile>();
        });

        _service = new TeacherSubjectService(_repo.Object, config.CreateMapper());
    }

    [Fact]
    public async Task GetAsync_ReturnsDtoWithNames()
    {
        _repo.Setup(r => r.GetAsync(1, 2)).ReturnsAsync(new TeacherSubject
        {
            Teacher = new Teacher { FullName = "שרה לוי" },
            Subject = new Subject { Name = "מתמטיקה" }
        });

        var result = await _service.GetAsync(1, 2);

        Assert.Equal("שרה לוי", result!.TeacherName);
        Assert.Equal("מתמטיקה", result.SubjectName);
    }

    [Fact]
    public async Task GetAsync_ReturnsNull_WhenNotFound()
    {
        _repo.Setup(r => r.GetAsync(1, 2)).ReturnsAsync((TeacherSubject?)null);

        Assert.Null(await _service.GetAsync(1, 2));
    }
}
