using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Microsoft.AspNetCore.Http;
using Moq;

namespace ClickAssign.Tests.Services;

public class TeacherServiceTests
{
    private readonly Mock<ITeacherRepository> _repo = new();
    private readonly Mock<IImageService> _images = new();
    private readonly TeacherService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public TeacherServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TeacherProfile>();
        });

        _service = new TeacherService(_repo.Object, _images.Object, config.CreateMapper());
    }

    [Fact]
    public async Task AddAsync_HashesPasswordBeforeSaving()
    {
        Teacher? saved = null;
        _repo.Setup(r => r.AddAsync(It.IsAny<Teacher>()))
             .Callback<Teacher>(x => saved = x)
             .ReturnsAsync((Teacher x) => x);

        await _service.AddAsync(new TeacherPostDto { Username = "sara", Password = "123456" });

        Assert.NotNull(saved);
        Assert.True(BCrypt.Net.BCrypt.Verify("123456", saved.PasswordHash));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Teacher?)null);

        Assert.Null(await _service.GetByIdAsync(99));
    }

    [Fact]
    public async Task AddAsync_SavesImageNameOnTeacher()
    {
        var file = new Mock<IFormFile>().Object;
        _images.Setup(i => i.SaveAsync(file)).ReturnsAsync("abc.jpg");
        _repo.Setup(r => r.AddAsync(It.IsAny<Teacher>())).ReturnsAsync((Teacher x) => x);

        var result = await _service.AddAsync(new TeacherPostDto { Password = "123456", ImageFile = file });

        Assert.Equal("abc.jpg", result.Image);
    }

    [Fact]
    public async Task AddAsync_DeletesImage_WhenSavingToDatabaseFails()
    {
        var file = new Mock<IFormFile>().Object;
        _images.Setup(i => i.SaveAsync(file)).ReturnsAsync("abc.jpg");
        _repo.Setup(r => r.AddAsync(It.IsAny<Teacher>())).ThrowsAsync(new InvalidOperationException());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(new TeacherPostDto { Password = "123456", ImageFile = file }));

        _images.Verify(i => i.Delete("abc.jpg"), Times.Once);
    }
}
