using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class MatchesControllerTests
{
    private readonly Mock<IMatchService> _service = new();
    private readonly MatchesController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public MatchesControllerTests()
    {
        _controller = new MatchesController(_service.Object);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((MatchDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new MatchDto { Id = 5 };
        _service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(dto);

        var result = await _controller.GetById(5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, okResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new MatchDto();
        _service.Setup(s => s.AddAsync(It.IsAny<MatchPostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new MatchPostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsConflict_WhenAlreadyExists()
    {
        _service.Setup(s => s.AddAsync(It.IsAny<MatchPostDto>()))
                .ThrowsAsync(new InvalidOperationException("שגיאה"));

        var result = await _controller.Post(new MatchPostDto());

        var error = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal("שגיאה", error.Value);
    }

    [Fact]
    public async Task Respond_ReturnsBadRequest_WhenResponseIsInvalid()
    {
        _service.Setup(s => s.RespondAsync(5, It.IsAny<MatchRespondDto>()))
                .ThrowsAsync(new ArgumentException("שגיאה"));

        var result = await _controller.Respond(5, new MatchRespondDto());

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
