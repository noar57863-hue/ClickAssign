using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repo = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly UserService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public UserServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<UserProfile>();
        });

        _service = new UserService(_repo.Object, _tokens.Object, config.CreateMapper());
    }

    private static User MakeUser(bool isActive = true) => new Teacher
    {
        Username = "sara",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
        IsActive = isActive
    };

    [Fact]
    public async Task LoginAsync_ReturnsUser_WhenPasswordIsCorrect()
    {
        _repo.Setup(r => r.GetByUsernameAsync("sara")).ReturnsAsync(MakeUser());

        _tokens.Setup(t => t.CreateToken(It.IsAny<UserDto>())).Returns("token");

        var result = await _service.LoginAsync(new UserLoginDto { Username = "sara", Password = "123456" });

        Assert.Equal("Teacher", result!.User.UserType);
        Assert.Equal("token", result.Token);
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenPasswordIsWrong()
    {
        _repo.Setup(r => r.GetByUsernameAsync("sara")).ReturnsAsync(MakeUser());

        Assert.Null(await _service.LoginAsync(new UserLoginDto { Username = "sara", Password = "000" }));
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenUserIsNotActive()
    {
        _repo.Setup(r => r.GetByUsernameAsync("sara")).ReturnsAsync(MakeUser(isActive: false));

        Assert.Null(await _service.LoginAsync(new UserLoginDto { Username = "sara", Password = "123456" }));
    }
}
