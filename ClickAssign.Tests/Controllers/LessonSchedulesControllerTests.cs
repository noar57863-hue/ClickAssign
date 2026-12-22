using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class LessonSchedulesControllerTests
{
    private readonly Mock<ILessonScheduleService> _service = new();
    private readonly LessonSchedulesController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public LessonSchedulesControllerTests()
    {
        _controller = new LessonSchedulesController(_service.Object);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((LessonScheduleDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new LessonScheduleDto { Id = 5 };
        _service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(dto);

        var result = await _controller.GetById(5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, okResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new LessonScheduleDto();
        _service.Setup(s => s.AddAsync(It.IsAny<LessonSchedulePostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new LessonSchedulePostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsBadRequest_WhenDataIsInvalid()
    {
        _service.Setup(s => s.AddAsync(It.IsAny<LessonSchedulePostDto>()))
                .ThrowsAsync(new ArgumentException("שגיאה"));

        var result = await _controller.Post(new LessonSchedulePostDto());

        var error = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("שגיאה", error.Value);
    }

    [Fact]
    public async Task Complete_ReturnsNotFound_WhenLessonDoesNotExist()
    {
        _service.Setup(s => s.CompleteAsync(99, It.IsAny<LessonScheduleCompleteDto>()))
                .ReturnsAsync((LessonScheduleDto?)null);

        var result = await _controller.Complete(99, new LessonScheduleCompleteDto());

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
