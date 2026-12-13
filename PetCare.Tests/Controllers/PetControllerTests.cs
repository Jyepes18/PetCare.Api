using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PetCare.Api.Controllers;
using PetCare.Services;
using PetCare.Services.Enum;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Tests.Controllers;

public class PetControllerTests
{
    private readonly Mock<IPetService> _service = new(MockBehavior.Strict);
    private readonly PetController _controller;

    public PetControllerTests()
    {
        _controller = new PetController(Mock.Of<ILogger<PetController>>(), _service.Object);
        _controller.Authenticate(17);
    }

    [Fact]
    public async Task Insert_UsesAuthenticatedOwnerWhenBodyContainsAnotherUserId()
    {
        var pet = new Pet { UsuarioId = 81, Nombre = "Max", Raza = "Criollo" };
        _service.Setup(x => x.InsertPet(It.Is<Pet>(p => p.UsuarioId == 17), CancellationToken.None))
            .ReturnsAsync(Result<string, int>.Success("Mascota registrada", 201));

        var response = await _controller.Insert(pet, CancellationToken.None);

        Assert.Equal(201, Assert.IsType<ObjectResult>(response).StatusCode);
        _service.VerifyAll();
    }

    [Theory]
    [InlineData(201)]
    [InlineData(400)]
    [InlineData(404)]
    public async Task Insert_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        Pet pet = new Pet { UsuarioId = 17, Nombre = "Max", Raza = "Criollo", TipoMascota = TipoMascota.Perro };
        var expected = status == 201
            ? Result<string, int>.Success("Mascota registrada correctamente", status)
            : Result<string, int>.Failure("Solicitud fallida", status);
        _service.Setup(x => x.InsertPet(pet, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Insert(pet, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.InsertPet(pet, ct), Times.Once);
    }

    [Fact]
    public async Task Insert_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        Pet pet = new Pet { UsuarioId = 17, Nombre = "Max", Raza = "Criollo", TipoMascota = TipoMascota.Perro };
        var error = new InvalidOperationException();
        _service.Setup(x => x.InsertPet(pet, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Insert(pet, ct));

        // Assert
        Assert.Same(error, exception);
        _service.Verify(x => x.InsertPet(pet, ct), Times.Once);
    }

    [Theory]
    [InlineData(200, 17, true)]
    [InlineData(200, 17, false)]
    [InlineData(400, 17, false)]
    public async Task GetPets_ReturnsServiceStatusAndBody(int status, int userId, bool hasPets)
    {
        _controller.Authenticate(userId);
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        Pet[] pets = hasPets ? [new Pet { UsuarioId = userId }] : [];
        var expected = status == 200
            ? Result<IEnumerable<Pet>, int>.Success(pets, status)
            : Result<IEnumerable<Pet>, int>.Failure("Solicitud fallida", status);
        _service.Setup(x => x.GetPets(userId, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetPets(ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.GetPets(userId, ct), Times.Once);
    }

    [Fact]
    public async Task GetPets_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int userId = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetPets(userId, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetPets(ct));

        // Assert
        Assert.Same(error, exception);
        _service.Verify(x => x.GetPets(userId, ct), Times.Once);
    }

    [Theory]
    [InlineData(200, 17)]
    [InlineData(404, 17)]
    [InlineData(404, 18)]
    [InlineData(400, 17)]
    public async Task GetPet_ReturnsServiceStatusAndBody(int status, int userId)
    {
        _controller.Authenticate(userId);
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 5;
        var expected = status == 200
            ? Result<Pet, int>.Success(new Pet { Id = id, UsuarioId = userId }, status)
            : Result<Pet, int>.Failure("No se encontró la mascota", status);
        _service.Setup(x => x.GetPet(id, userId, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.GetPet(id, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.GetPet(id, userId, ct), Times.Once);
    }

    [Fact]
    public async Task GetPet_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 5;
        int userId = 17;
        var error = new InvalidOperationException();
        _service.Setup(x => x.GetPet(id, userId, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.GetPet(id, ct));

        // Assert
        Assert.Same(error, exception);
        _service.Verify(x => x.GetPet(id, userId, ct), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    public async Task Update_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = status == 400 ? 0 : 5;
        Pet pet = new Pet { UsuarioId = 17, Nombre = "Max", Raza = "Criollo", TipoMascota = TipoMascota.Perro };
        var expected = status == 200
            ? Result<string, int>.Success("Mascota actualizada correctamente", status)
            : Result<string, int>.Failure("Solicitud fallida", status);
        _service.Setup(x => x.UpdatePet(id, pet, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Update(id, pet, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.UpdatePet(id, pet, ct), Times.Once);
    }

    [Fact]
    public async Task Update_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 5;
        Pet pet = new Pet { UsuarioId = 17, Nombre = "Max", Raza = "Criollo", TipoMascota = TipoMascota.Perro };
        var error = new InvalidOperationException();
        _service.Setup(x => x.UpdatePet(id, pet, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Update(id, pet, ct));

        // Assert
        Assert.Same(error, exception);
        _service.Verify(x => x.UpdatePet(id, pet, ct), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    [InlineData(409)]
    public async Task Delete_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = status == 400 ? 0 : 5;
        var expected = status == 200
            ? Result<string, int>.Success("Mascota eliminada correctamente", status)
            : Result<string, int>.Failure("Solicitud fallida", status);
        _service.Setup(x => x.DeletePet(id, 17, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Delete(id, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.DeletePet(id, 17, ct), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 5;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeletePet(id, 17, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Delete(id, ct));

        // Assert
        Assert.Same(error, exception);
        _service.Verify(x => x.DeletePet(id, 17, ct), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    public async Task Deactivate_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = status == 400 ? 0 : 5;
        var expected = status == 200
            ? Result<string, int>.Success("Mascota desactivada correctamente", status)
            : Result<string, int>.Failure("Solicitud fallida", status);
        _service.Setup(x => x.DeactivatePet(id, 17, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Deactivate(id, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.DeactivatePet(id, 17, ct), Times.Once);
    }

    [Fact]
    public async Task Deactivate_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 5;
        var error = new InvalidOperationException();
        _service.Setup(x => x.DeactivatePet(id, 17, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Deactivate(id, ct));

        // Assert
        Assert.Same(error, exception);
        _service.Verify(x => x.DeactivatePet(id, 17, ct), Times.Once);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(404)]
    public async Task Activate_ReturnsServiceStatusAndBody(int status)
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = status == 400 ? 0 : 5;
        var expected = status == 200
            ? Result<string, int>.Success("Mascota activada correctamente", status)
            : Result<string, int>.Failure("Solicitud fallida", status);
        _service.Setup(x => x.ActivatePet(id, 17, ct)).ReturnsAsync(expected);

        // Act
        var response = await _controller.Activate(id, ct);

        // Assert
        var httpResult = Assert.IsType<ObjectResult>(response);
        Assert.Equal(expected.StatusCode, httpResult.StatusCode);
        Assert.Same(expected, httpResult.Value);
        _service.Verify(x => x.ActivatePet(id, 17, ct), Times.Once);
    }

    [Fact]
    public async Task Activate_WhenServiceThrows_PropagatesException()
    {
        // Arrange
        using CancellationTokenSource source = new();
        CancellationToken ct = source.Token;
        int id = 5;
        var error = new InvalidOperationException();
        _service.Setup(x => x.ActivatePet(id, 17, ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _controller.Activate(id, ct));

        // Assert
        Assert.Same(error, exception);
        _service.Verify(x => x.ActivatePet(id, 17, ct), Times.Once);
    }
}
