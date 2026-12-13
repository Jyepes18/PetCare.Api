using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Models;
using PetCare.Services.Services;

namespace PetCare.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly CancellationToken _ct = new CancellationToken(true);
    private readonly UserService _service;
    private readonly User _user = new()
    {
        Nombre = "Ana",
        Correo = "ana@example.com",
        TipoUsuario = TipoUsuario.Prestador,
        Contrasena = "clave de prueba",
        Activo = false
    };
    private readonly UpdateUserRequest _update = new()
    {
        Nombre = "Juan",
        Correo = "juan@example.com",
        TipoUsuario = TipoUsuario.Prestador
    };

    public UserServiceTests()
    {
        _service = new UserService(Mock.Of<ILogger<UserService>>(), _repository.Object);
    }

    [Fact]
    public async Task InsertUser_MapsUserAndHashesPassword()
    {
        // Arrange
        UserEntity? inserted = null;
        _repository.Setup(x => x.InsertUser(It.IsAny<UserEntity>(), _ct))
            .Callback<UserEntity, CancellationToken>((entity, _) => inserted = entity)
            .ReturnsAsync(1);

        // Act
        var result = await _service.InsertUser(_user, _ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(201, result.StatusCode);
        Assert.Equal("Bienvenido Ana", result.Value);
        Assert.NotNull(inserted);
        Assert.Equal(_user.Nombre, inserted.Nombre);
        Assert.Equal(_user.Correo, inserted.Correo);
        Assert.Equal((int)_user.TipoUsuario, inserted.TipoUsuario);
        Assert.Equal(_user.Activo, inserted.Activo);
        Assert.Equal(_user.FechaCreacion, inserted.FechaCreacion);
        Assert.NotEqual(_user.Contrasena, inserted.Contrasena);
        Assert.Equal(PasswordVerificationResult.Success,
            new PasswordHasher<User>().VerifyHashedPassword(_user, inserted.Contrasena, _user.Contrasena));
        _repository.Verify(x => x.InsertUser(It.IsAny<UserEntity>(), _ct), Times.Once);
    }

    [Fact]
    public async Task InsertUser_WhenNoRowsInserted_ReturnsFailure()
    {
        // Arrange
        _repository.Setup(x => x.InsertUser(It.IsAny<UserEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.InsertUser(_user, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        Assert.Equal("No se pudo registrar", result.Error);
    }

    [Fact]
    public async Task GetUsers_MapsActiveAndInactiveUsersWithoutPasswords()
    {
        // Arrange
        UserEntity[] entities = [CreateEntity(2, false), CreateEntity(1, true)];
        _repository.Setup(x => x.GetUsers(_ct)).ReturnsAsync(entities);

        // Act
        var result = await _service.GetUsers(_ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.Collection(result.Value,
            user => AssertResponse(entities[0], user),
            user => AssertResponse(entities[1], user));
    }

    [Fact]
    public async Task GetUsers_WhenEmpty_ReturnsEmptyCollection()
    {
        // Arrange
        _repository.Setup(x => x.GetUsers(_ct)).ReturnsAsync(Array.Empty<UserEntity>());

        // Act
        var result = await _service.GetUsers(_ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetUserById_WhenFound_ReturnsUserWithoutPassword()
    {
        // Arrange
        UserEntity entity = CreateEntity(17, false);
        _repository.Setup(x => x.GetUserById(entity.Id, _ct)).ReturnsAsync(entity);

        // Act
        var result = await _service.GetUserById(entity.Id, _ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        AssertResponse(entity, result.Value);
        _repository.Verify(x => x.GetUserById(entity.Id, _ct), Times.Once);
    }

    [Fact]
    public async Task GetUserById_WhenMissing_ReturnsNotFound()
    {
        // Arrange
        _repository.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _service.GetUserById(17, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        Assert.Null(result.Value);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task UpdateUser_MapsEditableFieldsAndReturnsStatus(int rows, int status)
    {
        // Arrange
        int id = 17;
        _repository.Setup(x => x.UpdateUser(It.IsAny<UserEntity>(), _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.UpdateUser(id, _update, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        _repository.Verify(x => x.UpdateUser(It.Is<UserEntity>(u =>
            u.Id == id && u.Nombre == _update.Nombre && u.Correo == _update.Correo &&
            u.TipoUsuario == (int)_update.TipoUsuario), _ct), Times.Once);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task DeleteUser_ReturnsStatusForAffectedRows(int rows, int status)
    {
        // Arrange
        int id = 17;
        _repository.Setup(x => x.DeleteUser(id, _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.DeleteUser(id, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        _repository.Verify(x => x.DeleteUser(id, _ct), Times.Once);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task DeactivateUser_ReturnsStatusForAffectedRows(int rows, int status)
    {
        // Arrange
        int id = 17;
        _repository.Setup(x => x.DeactivateUser(id, _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.DeactivateUser(id, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        _repository.Verify(x => x.DeactivateUser(id, _ct), Times.Once);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task ActivateUser_ReturnsStatusForAffectedRows(int rows, int status)
    {
        // Arrange
        int id = 17;
        _repository.Setup(x => x.ActivateUser(id, _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.ActivateUser(id, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        _repository.Verify(x => x.ActivateUser(id, _ct), Times.Once);
    }

    [Fact]
    public async Task DeleteUser_WhenForeignKeyPreventsDeletion_ReturnsConflict()
    {
        // Arrange
        var error = new PostgresException("Usuario referenciado", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation);
        _repository.Setup(x => x.DeleteUser(17, _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.DeleteUser(17, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(409, result.StatusCode);
        Assert.Equal("El usuario tiene registros asociados", result.Error);
    }

    [Fact]
    public async Task DeactivateUser_WhenRepeated_ReturnsSuccessAgain()
    {
        // Arrange
        _repository.SetupSequence(x => x.DeactivateUser(17, _ct)).ReturnsAsync(1).ReturnsAsync(1);

        // Act
        var first = await _service.DeactivateUser(17, _ct);
        var repeated = await _service.DeactivateUser(17, _ct);

        // Assert
        Assert.True(first.IsSuccess);
        Assert.True(repeated.IsSuccess);
        Assert.Equal(200, repeated.StatusCode);
        _repository.Verify(x => x.DeactivateUser(17, _ct), Times.Exactly(2));
    }

    [Fact]
    public async Task ActivateUser_WhenRepeated_ReturnsSuccessAgain()
    {
        // Arrange
        _repository.SetupSequence(x => x.ActivateUser(17, _ct)).ReturnsAsync(1).ReturnsAsync(1);

        // Act
        var first = await _service.ActivateUser(17, _ct);
        var repeated = await _service.ActivateUser(17, _ct);

        // Assert
        Assert.True(first.IsSuccess);
        Assert.True(repeated.IsSuccess);
        Assert.Equal(200, repeated.StatusCode);
        _repository.Verify(x => x.ActivateUser(17, _ct), Times.Exactly(2));
    }

    [Fact]
    public async Task InsertUser_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _repository.Setup(x => x.InsertUser(It.IsAny<UserEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.InsertUser(_user, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task GetUsers_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _repository.Setup(x => x.GetUsers(_ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetUsers(_ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task GetUserById_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _repository.Setup(x => x.GetUserById(17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetUserById(17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task UpdateUser_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _repository.Setup(x => x.UpdateUser(It.IsAny<UserEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateUser(17, _update, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task DeleteUser_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _repository.Setup(x => x.DeleteUser(17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteUser(17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task DeactivateUser_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _repository.Setup(x => x.DeactivateUser(17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeactivateUser(17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task ActivateUser_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _repository.Setup(x => x.ActivateUser(17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ActivateUser(17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    private static UserEntity CreateEntity(int id, bool active)
    {
        return new UserEntity
        {
            Id = id,
            Nombre = $"Usuario {id}",
            Correo = $"usuario{id}@example.com",
            Contrasena = "valor privado",
            TipoUsuario = (int)TipoUsuario.Prestador,
            Activo = active,
            FechaCreacion = DateTime.UtcNow.AddDays(-1),
            FechaActualizacion = active ? null : DateTime.UtcNow
        };
    }

    private static void AssertResponse(UserEntity entity, UserResponse response)
    {
        Assert.Equal(entity.Id, response.Id);
        Assert.Equal(entity.Nombre, response.Nombre);
        Assert.Equal(entity.Correo, response.Correo);
        Assert.Equal((TipoUsuario)entity.TipoUsuario, response.TipoUsuario);
        Assert.Equal(entity.Activo, response.Activo);
        Assert.Equal(entity.FechaCreacion, response.FechaCreacion);
        Assert.Equal(entity.FechaActualizacion, response.FechaActualizacion);
        string json = JsonSerializer.Serialize(response);
        Assert.DoesNotContain("contrasena", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(entity.Contrasena, json);
    }
}
