using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PetCare.Api.Controllers;
using PetCare.Services;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Tests.Controllers;

public class CategoryControllerTests
{
    private readonly Mock<ICategoryService> _service = new(MockBehavior.Strict);
    private readonly CategoryController _controller;

    public CategoryControllerTests()
    {
        _controller = new CategoryController(Mock.Of<ILogger<CategoryController>>(), _service.Object);
    }

    [Theory]
    [InlineData(201)]
    [InlineData(400)]
    [InlineData(409)]
    public async Task Insert_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        Category category = new Category { Nombre = "Paseo" };
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.InsertCategory(category, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Insert(category, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.InsertCategory(category, source.Token), Times.Once);
    }

    [Fact]
    public async Task Insert_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        Category category = new Category { Nombre = "Paseo" };
        var error = new InvalidOperationException();
        _service.Setup(x => x.InsertCategory(category, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Insert(category, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.InsertCategory(category, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200, null)]
    [InlineData(200, true)]
    [InlineData(200, false)]
    public async Task GetCategories_ForwardsArgumentsAndReturnsServiceResult(int status, bool? active)
    {
        // Arrange
        using CancellationTokenSource source = new();

        var expected = status < 400
            ? Result<IEnumerable<Category>, int>.Success(new[] { new Category { Nombre = "Paseo" } }, status)
            : Result<IEnumerable<Category>, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.GetCategories(active, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetCategories(active, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.GetCategories(active, source.Token), Times.Once);
    }

    [Fact]
    public async Task GetCategories_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();

        bool? active = null;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetCategories(active, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetCategories(active, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.GetCategories(active, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    public async Task GetCategory_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var expected = status < 400
            ? Result<Category, int>.Success(new Category { Nombre = "Paseo" }, status)
            : Result<Category, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.GetCategory(categoryId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetCategory(categoryId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.GetCategory(categoryId, source.Token), Times.Once);
    }

    [Fact]
    public async Task GetCategory_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetCategory(categoryId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetCategory(categoryId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.GetCategory(categoryId, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    [InlineData(409)]
    public async Task Update_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        Category category = new Category { Nombre = "Paseo" };
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.UpdateCategory(categoryId, category, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Update(categoryId, category, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.UpdateCategory(categoryId, category, source.Token), Times.Once);
    }

    [Fact]
    public async Task Update_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        Category category = new Category { Nombre = "Paseo" };
        var error = new InvalidOperationException();
        _service.Setup(x => x.UpdateCategory(categoryId, category, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Update(categoryId, category, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.UpdateCategory(categoryId, category, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    [InlineData(409)]
    public async Task Delete_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.DeleteCategory(categoryId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Delete(categoryId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.DeleteCategory(categoryId, source.Token), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeleteCategory(categoryId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Delete(categoryId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.DeleteCategory(categoryId, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    [InlineData(409)]
    public async Task Deactivate_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.DeactivateCategory(categoryId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Deactivate(categoryId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.DeactivateCategory(categoryId, source.Token), Times.Once);
    }

    [Fact]
    public async Task Deactivate_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeactivateCategory(categoryId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Deactivate(categoryId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.DeactivateCategory(categoryId, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    [InlineData(409)]
    public async Task Activate_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.ActivateCategory(categoryId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Activate(categoryId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.ActivateCategory(categoryId, source.Token), Times.Once);
    }

    [Fact]
    public async Task Activate_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int categoryId = 8;
        var error = new InvalidOperationException();
        _service.Setup(x => x.ActivateCategory(categoryId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Activate(categoryId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.ActivateCategory(categoryId, source.Token), Times.Once);
    }
}
