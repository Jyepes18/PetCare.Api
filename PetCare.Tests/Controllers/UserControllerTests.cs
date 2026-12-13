using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PetCare.Api.Controllers;
using PetCare.Services;
using PetCare.Services.Enum;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Tests.Controllers;

public class UserControllerTests
{
    private readonly Mock<IUserService> _service = new();
    private readonly UserController _controller;

    public UserControllerTests()
    {
        _controller = new UserController(Mock.Of<ILogger<UserController>>(), _service.Object);
        _controller.Authenticate(17);
    }

    [Theory]
    [InlineData(201)]
    [InlineData(400)]
    public async Task Insert_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        User user = new User { Nombre = "Ana", Correo = "ana@example.com", Contrasena = "prueba" };
        var expected = status == 201
            ? Result<string, int>.Success("Bienvenido Ana", status)
            : Result<string, int>.Failure("Error", status);
        _service.Setup(x => x.InsertUser(user, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Insert(user, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.InsertUser(user, ct), Times.Once);
    }

    [Fact]
    public async Task Insert_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        User user = new User { Nombre = "Ana", Correo = "ana@example.com", Contrasena = "prueba" };
        var error = new InvalidOperationException();
        _service.Setup(x => x.InsertUser(user, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.Insert(user, ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task GetUsers_ReturnsServiceStatusAndBody()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        var expected = Result<IEnumerable<UserResponse>, int>.Success(Array.Empty<UserResponse>(), 200);
        _service.Setup(x => x.GetUsers(ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetUsers(ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.GetUsers(ct), Times.Once);
    }

    [Fact]
    public async Task GetUsers_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetUsers(ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.GetUsers(ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(404)]
    public async Task GetUserById_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var expected = status == 200
            ? Result<UserResponse, int>.Success(new UserResponse { Id = id }, status)
            : Result<UserResponse, int>.Failure("Error", status);
        _service.Setup(x => x.GetUserById(id, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetUserById(ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.GetUserById(id, ct), Times.Once);
    }

    [Fact]
    public async Task GetUserById_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetUserById(id, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.GetUserById(ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(404)]
    public async Task UpdateUser_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        UpdateUserRequest user = new UpdateUserRequest { Nombre = "Ana", Correo = "ana@example.com", TipoUsuario = TipoUsuario.Cliente };
        var expected = status == 200
            ? Result<string, int>.Success("Usuario actualizado", status)
            : Result<string, int>.Failure("Error", status);
        _service.Setup(x => x.UpdateUser(id, user, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.UpdateUser(user, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.UpdateUser(id, user, ct), Times.Once);
    }

    [Fact]
    public async Task UpdateUser_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        UpdateUserRequest user = new UpdateUserRequest { Nombre = "Ana", Correo = "ana@example.com", TipoUsuario = TipoUsuario.Cliente };
        var error = new InvalidOperationException();
        _service.Setup(x => x.UpdateUser(id, user, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.UpdateUser(user, ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(404)]
    [InlineData(409)]
    public async Task DeleteUser_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var expected = status == 200
            ? Result<string, int>.Success("Usuario eliminado", status)
            : Result<string, int>.Failure("Error", status);
        _service.Setup(x => x.DeleteUser(id, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.DeleteUser(ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.DeleteUser(id, ct), Times.Once);
    }

    [Fact]
    public async Task DeleteUser_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeleteUser(id, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.DeleteUser(ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(404)]
    public async Task DeactivateUser_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var expected = status == 200
            ? Result<string, int>.Success("Usuario desactivado", status)
            : Result<string, int>.Failure("Error", status);
        _service.Setup(x => x.DeactivateUser(id, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.DeactivateUser(ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.DeactivateUser(id, ct), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(404)]
    public async Task ActivateUser_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var expected = status == 200
            ? Result<string, int>.Success("Usuario activado", status)
            : Result<string, int>.Failure("Error", status);
        _service.Setup(x => x.ActivateUser(id, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.ActivateUser(ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.ActivateUser(id, ct), Times.Once);
    }

    [Fact]
    public async Task DeactivateUser_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeactivateUser(id, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.DeactivateUser(ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task ActivateUser_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.ActivateUser(id, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.ActivateUser(ct));

        // Assert
        Assert.Same(error, exception);
    }
}
