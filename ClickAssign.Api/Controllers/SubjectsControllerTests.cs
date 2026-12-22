using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class SubjectsControllerTests
{
    private readonly Mock<ISubjectService> _service = new();
    private readonly SubjectsController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public SubjectsControllerTests()
    {
        _controller = new SubjectsController(_service.Object);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((SubjectDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new SubjectDto { Id = 5 };
        _service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(dto);

        var result = await _controller.GetById(5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, okResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new SubjectDto();
        _service.Setup(s => s.AddAsync(It.IsAny<SubjectPostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new SubjectPostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsBadRequest_WhenDataIsInvalid()
    {
        _service.Setup(s => s.AddAsync(It.IsAny<SubjectPostDto>()))
                .ThrowsAsync(new ArgumentException("שגיאה"));

        var result = await _controller.Post(new SubjectPostDto());

        var error = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("שגיאה", error.Value);
    }

    [Fact]
    public async Task Post_ReturnsConflict_WhenAlreadyExists()
    {
        _service.Setup(s => s.AddAsync(It.IsAny<SubjectPostDto>()))
                .ThrowsAsync(new InvalidOperationException("שגיאה"));

        var result = await _controller.Post(new SubjectPostDto());

        var error = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal("שגיאה", error.Value);
    }
}
