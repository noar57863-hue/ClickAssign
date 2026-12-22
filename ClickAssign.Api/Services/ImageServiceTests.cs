using BLL.Services;
using Microsoft.AspNetCore.Http;

namespace ClickAssign.Tests.Services;

public class ImageServiceTests : IDisposable
{
    private readonly string _folder;
    private readonly ImageService _service;

    // תיקייה זמנית חדשה לכל בדיקה
    public ImageServiceTests()
    {
        _folder = Directory.CreateTempSubdirectory().FullName;
        _service = new ImageService(_folder);
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private static FormFile MakeFile(string name, int length = 3) =>
        new(new MemoryStream(new byte[length]), 0, length, "ImageFile", name);

    [Fact]
    public async Task SaveAsync_SavesFileWithNewName()
    {
        var fileName = await _service.SaveAsync(MakeFile("me.PNG"));

        Assert.EndsWith(".png", fileName);
        Assert.NotEqual("me.png", fileName);
        Assert.True(File.Exists(Path.Combine(_folder, fileName)));
    }

    [Theory]
    [InlineData("virus.exe", 3)]
    [InlineData("big.jpg", 5 * 1024 * 1024 + 1)]
    [InlineData("empty.jpg", 0)]
    public async Task SaveAsync_Throws_WhenFileIsInvalid(string name, int length)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveAsync(MakeFile(name, length)));

        Assert.Empty(Directory.GetFiles(_folder));
    }
}
