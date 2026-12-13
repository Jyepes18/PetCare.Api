using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PetCare.Api.Controllers;
using PetCare.Services;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Tests.Controllers;

public class ProviderControllerTests
{
    private readonly Mock<IProviderService> _service = new(MockBehavior.Strict);
    private readonly ProviderController _controller;

    public ProviderControllerTests()
    {
        _controller = new ProviderController(Mock.Of<ILogger<ProviderController>>(), _service.Object);
        _controller.Authenticate(17);
    }

    [Theory]
    [InlineData(201)]
    [InlineData(400)]
    [InlineData(403)]
    [InlineData(404)]
    [InlineData(409)]
    public async Task Insert_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        Provider provider = new Provider { UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300", Descripcion = "Paseos" };
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.InsertProvider(provider, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Insert(provider, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.InsertProvider(provider, source.Token), Times.Once);
    }

    [Fact]
    public async Task Insert_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        Provider provider = new Provider { UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300", Descripcion = "Paseos" };
        var error = new InvalidOperationException();
        _service.Setup(x => x.InsertProvider(provider, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Insert(provider, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.InsertProvider(provider, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200, null)]
    [InlineData(200, true)]
    [InlineData(200, false)]
    public async Task GetProviders_ForwardsArgumentsAndReturnsServiceResult(int status, bool? active)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int? categoryId = 8;
        string? businessName = "Huellitas";
        var expected = status < 400
            ? Result<IEnumerable<Provider>, int>.Success(new[] { new Provider { UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300", Descripcion = "Paseos" } }, status)
            : Result<IEnumerable<Provider>, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.GetProviders(categoryId, businessName, active, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetProviders(categoryId, businessName, active, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.GetProviders(categoryId, businessName, active, source.Token), Times.Once);
    }

    [Fact]
    public async Task GetProviders_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int? categoryId = 8;
        string? businessName = "Huellitas";
        bool? active = null;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetProviders(categoryId, businessName, active, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetProviders(categoryId, businessName, active, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.GetProviders(categoryId, businessName, active, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    public async Task GetProvider_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int providerId = 41;
        var expected = status < 400
            ? Result<Provider, int>.Success(new Provider { UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300", Descripcion = "Paseos" }, status)
            : Result<Provider, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.GetProvider(providerId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetProvider(providerId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.GetProvider(providerId, source.Token), Times.Once);
    }

    [Fact]
    public async Task GetProvider_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int providerId = 41;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetProvider(providerId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetProvider(providerId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.GetProvider(providerId, source.Token), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    public async Task GetProviderByUserId_ForwardsArgumentsAndReturnsServiceResult(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        int userId = 17;
        var expected = status < 400
            ? Result<Provider, int>.Success(new Provider { UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300", Descripcion = "Paseos" }, status)
            : Result<Provider, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.GetProviderByUserId(userId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetProviderByUserId(source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.GetProviderByUserId(userId, source.Token), Times.Once);
    }

    [Fact]
    public async Task GetProviderByUserId_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int userId = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetProviderByUserId(userId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetProviderByUserId(source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.GetProviderByUserId(userId, source.Token), Times.Once);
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
        int providerId = 41;
        int userId = 17;
        Provider provider = new Provider { UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300", Descripcion = "Paseos" };
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.UpdateProvider(providerId, userId, provider, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Update(providerId, provider, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.UpdateProvider(providerId, userId, provider, source.Token), Times.Once);
    }

    [Fact]
    public async Task Update_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int providerId = 41;
        int userId = 17;
        Provider provider = new Provider { UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300", Descripcion = "Paseos" };
        var error = new InvalidOperationException();
        _service.Setup(x => x.UpdateProvider(providerId, userId, provider, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Update(providerId, provider, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.UpdateProvider(providerId, userId, provider, source.Token), Times.Once);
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
        int providerId = 41;
        int userId = 17;
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.DeleteProvider(providerId, userId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Delete(providerId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.DeleteProvider(providerId, userId, source.Token), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int providerId = 41;
        int userId = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeleteProvider(providerId, userId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Delete(providerId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.DeleteProvider(providerId, userId, source.Token), Times.Once);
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
        int providerId = 41;
        int userId = 17;
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.DeactivateProvider(providerId, userId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Deactivate(providerId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.DeactivateProvider(providerId, userId, source.Token), Times.Once);
    }

    [Fact]
    public async Task Deactivate_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int providerId = 41;
        int userId = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeactivateProvider(providerId, userId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Deactivate(providerId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.DeactivateProvider(providerId, userId, source.Token), Times.Once);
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
        int providerId = 41;
        int userId = 17;
        var expected = status < 400
            ? Result<string, int>.Success("Operación correcta", status)
            : Result<string, int>.Failure("Operación rechazada", status);
        _service.Setup(x => x.ActivateProvider(providerId, userId, source.Token)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Activate(providerId, source.Token);

        // Assert
        var http = Assert.IsType<ObjectResult>(response);
        Assert.Equal(status, http.StatusCode);
        Assert.Same(expected, http.Value);
        _service.Verify(x => x.ActivateProvider(providerId, userId, source.Token), Times.Once);
    }

    [Fact]
    public async Task Activate_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        int providerId = 41;
        int userId = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.ActivateProvider(providerId, userId, source.Token)).ThrowsAsync(error);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Activate(providerId, source.Token));

        // Assert
        Assert.Same(error, actual);
        _service.Verify(x => x.ActivateProvider(providerId, userId, source.Token), Times.Once);
    }
}
