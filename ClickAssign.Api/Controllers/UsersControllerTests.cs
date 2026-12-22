using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _service = new();
    private readonly UsersController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public UsersControllerTests()
    {
        _controller = new UsersController(_service.Object);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((UserDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new UserDto { Id = 5 };
        _service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(dto);

        var result = await _controller.GetById(5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, okResult.Value);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenDetailsAreWrong()
    {
        _service.Setup(s => s.LoginAsync(It.IsAny<UserLoginDto>())).ReturnsAsync((LoginResponseDto?)null);

        var result = await _controller.Login(new UserLoginDto());

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }
}
