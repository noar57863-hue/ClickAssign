using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class SubstitutionRequestsControllerTests
{
    private readonly Mock<ISubstitutionRequestService> _service = new();
    private readonly SubstitutionRequestsController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public SubstitutionRequestsControllerTests()
    {
        _controller = new SubstitutionRequestsController(_service.Object);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((SubstitutionRequestDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new SubstitutionRequestDto { Id = 5 };
        _service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(dto);

        var result = await _controller.GetById(5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, okResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new SubstitutionRequestDto();
        _service.Setup(s => s.AddAsync(It.IsAny<SubstitutionRequestPostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new SubstitutionRequestPostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }

    [Fact]
    public async Task Post_ReturnsBadRequest_WhenDataIsInvalid()
    {
        _service.Setup(s => s.AddAsync(It.IsAny<SubstitutionRequestPostDto>()))
                .ThrowsAsync(new ArgumentException("שגיאה"));

        var result = await _controller.Post(new SubstitutionRequestPostDto());

        var error = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("שגיאה", error.Value);
    }

    [Fact]
    public async Task Put_ReturnsNotFound_WhenRequestDoesNotExist()
    {
        _service.Setup(s => s.UpdateAsync(99, It.IsAny<SubstitutionRequestUpdateDto>()))
                .ReturnsAsync((SubstitutionRequestDto?)null);

        var result = await _controller.Put(99, new SubstitutionRequestUpdateDto());

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
