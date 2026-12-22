using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class TeachersControllerTests
{
    private readonly Mock<ITeacherService> _service = new();
    private readonly TeachersController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public TeachersControllerTests()
    {
        _controller = new TeachersController(_service.Object);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((TeacherDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new TeacherDto { Id = 5 };
        _service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(dto);

        var result = await _controller.GetById(5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, okResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new TeacherDto();
        _service.Setup(s => s.AddAsync(It.IsAny<TeacherPostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new TeacherPostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }
}
