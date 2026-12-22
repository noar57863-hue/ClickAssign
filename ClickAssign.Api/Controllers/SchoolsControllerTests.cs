using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class SchoolsControllerTests
{
    private readonly Mock<ISchoolService> _service = new();
    private readonly SchoolsController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public SchoolsControllerTests()
    {
        _controller = new SchoolsController(_service.Object);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((SchoolDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new SchoolDto { Id = 5 };
        _service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(dto);

        var result = await _controller.GetById(5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, okResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new SchoolDto();
        _service.Setup(s => s.AddAsync(It.IsAny<SchoolPostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new SchoolPostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsBadRequest_WhenDataIsInvalid()
    {
        _service.Setup(s => s.AddAsync(It.IsAny<SchoolPostDto>()))
                .ThrowsAsync(new ArgumentException("שגיאה"));

        var result = await _controller.Post(new SchoolPostDto());

        var error = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("שגיאה", error.Value);
    }

    [Fact]
    public async Task Post_ReturnsConflict_WhenAlreadyExists()
    {
        _service.Setup(s => s.AddAsync(It.IsAny<SchoolPostDto>()))
                .ThrowsAsync(new InvalidOperationException("שגיאה"));

        var result = await _controller.Post(new SchoolPostDto());

        var error = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal("שגיאה", error.Value);
    }
}
