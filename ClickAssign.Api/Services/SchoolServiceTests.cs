using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class SchoolServiceTests
{
    private readonly Mock<ISchoolRepository> _repo = new();
    private readonly Mock<ISchoolTypeRepository> _types = new();
    private readonly Mock<IManagerRepository> _managers = new();
    private readonly SchoolService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public SchoolServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SchoolProfile>();
        });

        _service = new SchoolService(_repo.Object, _types.Object, _managers.Object, config.CreateMapper());
    }

    private static SchoolPostDto ValidDto() => new()
    {
        Name = " אור ",
        City = "ירושלים",
        SchoolTypeId = 1,
        ManagerId = 2
    };

    private void SetupExistingTypeAndManager()
    {
        _types.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new SchoolType { Id = 1 });
        _managers.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Manager { Id = 2 });
    }

    [Fact]
    public async Task AddAsync_TrimsNameAndSaves_WhenValid()
    {
        SetupExistingTypeAndManager();
        _repo.Setup(r => r.AddAsync(It.IsAny<School>())).ReturnsAsync((School s) => s);

        var result = await _service.AddAsync(ValidDto());

        Assert.Equal("אור", result.Name);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenManagerAlreadyHasSchoolWithThatName()
    {
        SetupExistingTypeAndManager();
        _repo.Setup(r => r.GetByManagerAndNameAsync(2, "אור")).ReturnsAsync(new School());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddAsync(ValidDto()));

        _repo.Verify(r => r.AddAsync(It.IsAny<School>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenSchoolTypeDoesNotExist()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddAsync(ValidDto()));
    }
}
