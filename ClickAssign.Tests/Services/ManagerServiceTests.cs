using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class ManagerServiceTests
{
    private readonly Mock<IManagerRepository> _repo = new();
    private readonly ManagerService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public ManagerServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ManagerProfile>();
        });

        _service = new ManagerService(_repo.Object, config.CreateMapper());
    }

    [Fact]
    public async Task AddAsync_HashesPasswordBeforeSaving()
    {
        Manager? saved = null;
        _repo.Setup(r => r.AddAsync(It.IsAny<Manager>()))
             .Callback<Manager>(m => saved = m)
             .ReturnsAsync((Manager m) => m);

        await _service.AddAsync(new ManagerPostDto { Username = "rachel", Password = "123456" });

        Assert.NotNull(saved);
        Assert.NotEqual("123456", saved.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("123456", saved.PasswordHash));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Manager?)null);

        Assert.Null(await _service.GetByIdAsync(99));
    }
}
