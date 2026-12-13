using Microsoft.Extensions.Logging;
using Moq;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Models;
using PetCare.Services.Services;

namespace PetCare.Tests.Services;

public class PetServiceTests : IDisposable
{
    // 101 characters, one more than the database limit.
    private const string LongText = "12345678901234567890123456789012345678901234567890" +
                                    "123456789012345678901234567890123456789012345678901";
    private readonly Mock<IPetRepository> _pets = new(MockBehavior.Strict);
    private readonly Mock<IUserRepository> _users = new(MockBehavior.Strict);
    private readonly CancellationTokenSource _source = new();
    private readonly CancellationToken _ct;
    private readonly PetService _service;
    private readonly Pet _pet = new()
    {
        Id = 99,
        UsuarioId = 17,
        Nombre = "Max",
        TipoMascota = TipoMascota.Otro,
        Raza = "Criollo",
        Edad = 0,
        Activo = false,
        FechaCreacion = DateTime.UnixEpoch,
        FechaActualizacion = DateTime.UnixEpoch
    };

    public PetServiceTests()
    {
        _ct = _source.Token;
        _service = new PetService(Mock.Of<ILogger<PetService>>(), _pets.Object, _users.Object);
    }

    public void Dispose() => _source.Dispose();

    [Fact]
    public async Task InsertPet_WhenOwnerExists_RegistersActivePet()
    {
        // Arrange
        DateTime before = DateTime.UtcNow;
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync(new UserEntity { Id = 17 });
        PetEntity? inserted = null;
        _pets.Setup(x => x.InsertPet(It.IsAny<PetEntity>(), _ct))
            .Callback<PetEntity, CancellationToken>((entity, _) => inserted = entity)
            .ReturnsAsync(1);

        // Act
        var result = await _service.InsertPet(_pet, _ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(201, result.StatusCode);
        Assert.Equal("Mascota registrada correctamente", result.Value);
        Assert.NotNull(inserted);
        Assert.Equal(0, inserted.Id);
        Assert.Equal(_pet.UsuarioId, inserted.UsuarioId);
        Assert.Equal(_pet.Nombre, inserted.Nombre);
        Assert.Equal((int)_pet.TipoMascota, inserted.TipoMascota);
        Assert.Equal(_pet.Raza, inserted.Raza);
        Assert.Equal(_pet.Edad, inserted.Edad);
        Assert.True(inserted.Activo);
        Assert.Equal(DateTimeKind.Utc, inserted.FechaCreacion.Kind);
        Assert.InRange(inserted.FechaCreacion, before, DateTime.UtcNow);
        Assert.Null(inserted.FechaActualizacion);
        _users.Verify(x => x.GetUserById(17, _ct), Times.Once);
        _pets.Verify(x => x.InsertPet(It.IsAny<PetEntity>(), _ct), Times.Once);
    }

    [Fact]
    public async Task InsertPet_WhenNoRowsInserted_ReturnsBadRequest()
    {
        // Arrange
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync(new UserEntity { Id = 17 });
        _pets.Setup(x => x.InsertPet(It.IsAny<PetEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.InsertPet(_pet, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        Assert.Equal("No se pudo registrar la mascota", result.Error);
    }

    [Fact]
    public async Task InsertPet_WhenOwnerIsMissing_SkipsInsert()
    {
        // Arrange
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _service.InsertPet(_pet, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("", "Criollo", 1, 0)]
    [InlineData("   ", "Criollo", 1, 0)]
    [InlineData(LongText, "Criollo", 1, 0)]
    [InlineData("Max", "", 1, 0)]
    [InlineData("Max", "   ", 1, 0)]
    [InlineData("Max", LongText, 1, 0)]
    [InlineData("Max", "Criollo", 0, 0)]
    [InlineData("Max", "Criollo", 4, 0)]
    [InlineData("Max", "Criollo", 1, -1)]
    public async Task InsertPet_WhenFieldsAreInvalid_SkipsRepository(string name, string breed, int type, int age)
    {
        // Arrange
        _pet.Nombre = name;
        _pet.Raza = breed;
        _pet.TipoMascota = (TipoMascota)type;
        _pet.Edad = age;

        // Act
        var result = await _service.InsertPet(_pet, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("", "Criollo", 1, 0)]
    [InlineData("   ", "Criollo", 1, 0)]
    [InlineData(LongText, "Criollo", 1, 0)]
    [InlineData("Max", "", 1, 0)]
    [InlineData("Max", "   ", 1, 0)]
    [InlineData("Max", LongText, 1, 0)]
    [InlineData("Max", "Criollo", 0, 0)]
    [InlineData("Max", "Criollo", 4, 0)]
    [InlineData("Max", "Criollo", 1, -1)]
    public async Task UpdatePet_WhenFieldsAreInvalid_SkipsRepository(string name, string breed, int type, int age)
    {
        // Arrange
        _pet.Nombre = name;
        _pet.Raza = breed;
        _pet.TipoMascota = (TipoMascota)type;
        _pet.Edad = age;

        // Act
        var result = await _service.UpdatePet(5, _pet, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InsertPet_WhenIdIsInvalid_SkipsRepository(int userId)
    {
        // Arrange
        _pet.UsuarioId = userId;

        // Act
        var result = await _service.InsertPet(_pet, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
        _users.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetPets_WhenIdIsInvalid_SkipsRepository(int userId)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.GetPets(userId, ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, 17)]
    [InlineData(-1, 17)]
    [InlineData(5, 0)]
    [InlineData(5, -1)]
    public async Task GetPet_WhenIdIsInvalid_SkipsRepository(int id, int userId)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.GetPet(id, userId, ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdatePet_WhenIdIsInvalid_SkipsRepository(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.UpdatePet(id, _pet, ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeletePet_WhenIdIsInvalid_SkipsRepository(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.DeletePet(id, 17, ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeactivatePet_WhenIdIsInvalid_SkipsRepository(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.DeactivatePet(id, 17, ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ActivatePet_WhenIdIsInvalid_SkipsRepository(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.ActivatePet(id, 17, ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        _pets.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetPets_WhenUserHasPets_ReturnSuccess()
    {
        // Arrange
        int userId = 17;
        PetEntity[] pets =
        [
            new PetEntity { Id = 8, UsuarioId = userId, Nombre = "Max", TipoMascota = 1, Raza = "Golden Retriever",
                Edad = 3, Activo = true, FechaCreacion = DateTime.UnixEpoch },
            new PetEntity { Id = 5, UsuarioId = userId, Nombre = "Luna", TipoMascota = 2, Raza = "Criollo",
                Edad = 2, Activo = false, FechaCreacion = DateTime.UnixEpoch, FechaActualizacion = DateTime.UtcNow }
        ];
        _pets.Setup(x => x.GetPets(userId, _ct)).ReturnsAsync(pets);

        // Act
        var result = await _service.GetPets(userId, _ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.Collection(result.Value,
            pet => AssertMappedPet(pets[0], pet),
            pet => AssertMappedPet(pets[1], pet));
        _pets.Verify(x => x.GetPets(userId, _ct), Times.Once);
    }

    [Fact]
    public async Task GetPets_WhenUserHasNoPets_ReturnsEmptyCollection()
    {
        // Arrange
        _pets.Setup(x => x.GetPets(17, _ct)).ReturnsAsync(Array.Empty<PetEntity>());

        // Act
        var result = await _service.GetPets(17, _ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetPet_WhenOwnedByUser_ReturnsMappedPet()
    {
        // Arrange
        PetEntity entity = new PetEntity
        {
            Id = 5, UsuarioId = 17, Nombre = "Luna", TipoMascota = 2, Raza = "Criollo", Edad = 2,
            Activo = false, FechaCreacion = DateTime.UnixEpoch, FechaActualizacion = DateTime.UtcNow
        };
        _pets.Setup(x => x.GetPet(5, 17, _ct)).ReturnsAsync(entity);

        // Act
        var result = await _service.GetPet(5, 17, _ct);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        AssertMappedPet(entity, result.Value);
        _pets.Verify(x => x.GetPet(5, 17, _ct), Times.Once);
    }

    [Theory]
    [InlineData(999, 17)] // Missing pet
    [InlineData(5, 18)]   // Pet belongs to user 17
    public async Task GetPet_WhenMissingOrOwnedByAnotherUser_ReturnsNotFound(int id, int userId)
    {
        // Arrange
        _pets.Setup(x => x.GetPet(id, userId, _ct)).ReturnsAsync((PetEntity?)null);

        // Act
        var result = await _service.GetPet(id, userId, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal("No se encontró la mascota", result.Error);
        _pets.Verify(x => x.GetPet(id, userId, _ct), Times.Once);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task UpdatePet_ReturnsStatusForAffectedRows(int rows, int status)
    {
        // Arrange
        _pet.UsuarioId = 0;
        _pets.Setup(x => x.UpdatePet(It.IsAny<PetEntity>(), _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.UpdatePet(5, _pet, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        if (result.IsSuccess)
            Assert.Equal("Mascota actualizada correctamente", result.Value);
        else
            Assert.Equal("No se encontró la mascota", result.Error);
        _pets.Verify(x => x.UpdatePet(It.Is<PetEntity>(entity =>
            entity.Id == 5 && entity.Nombre == _pet.Nombre && entity.TipoMascota == (int)_pet.TipoMascota &&
            entity.Raza == _pet.Raza && entity.Edad == _pet.Edad), _ct), Times.Once);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task DeletePet_ReturnsStatusForAffectedRows(int rows, int status)
    {
        // Arrange
        _pets.Setup(x => x.DeletePet(5, 17, _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.DeletePet(5, 17, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        if (result.IsSuccess)
            Assert.Equal("Mascota eliminada correctamente", result.Value);
        else
            Assert.Equal("No se encontró la mascota", result.Error);
        _pets.Verify(x => x.DeletePet(5, 17, _ct), Times.Once);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task DeactivatePet_ReturnsStatusForAffectedRows(int rows, int status)
    {
        // Arrange
        _pets.Setup(x => x.DeactivatePet(5, 17, _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.DeactivatePet(5, 17, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        if (result.IsSuccess)
            Assert.Equal("Mascota desactivada correctamente", result.Value);
        else
            Assert.Equal("No se encontró la mascota", result.Error);
        _pets.Verify(x => x.DeactivatePet(5, 17, _ct), Times.Once);
        _pets.Verify(x => x.DeletePet(It.IsAny<int>(), 17, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(1, 200)]
    [InlineData(0, 404)]
    public async Task ActivatePet_ReturnsStatusForAffectedRows(int rows, int status)
    {
        // Arrange
        _pets.Setup(x => x.ActivatePet(5, 17, _ct)).ReturnsAsync(rows);

        // Act
        var result = await _service.ActivatePet(5, 17, _ct);

        // Assert
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(rows > 0, result.IsSuccess);
        if (result.IsSuccess)
            Assert.Equal("Mascota activada correctamente", result.Value);
        else
            Assert.Equal("No se encontró la mascota", result.Error);
        _pets.Verify(x => x.ActivatePet(5, 17, _ct), Times.Once);
        _pets.Verify(x => x.DeletePet(It.IsAny<int>(), 17, It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeactivatePet_WhenRepeated_ReturnsSuccessAgain()
    {
        // Arrange
        _pets.Setup(x => x.DeactivatePet(5, 17, _ct)).ReturnsAsync(1);

        // Act
        var first = await _service.DeactivatePet(5, 17, _ct);
        var repeated = await _service.DeactivatePet(5, 17, _ct);

        // Assert
        Assert.True(first.IsSuccess);
        Assert.True(repeated.IsSuccess);
        Assert.Equal(200, repeated.StatusCode);
        _pets.Verify(x => x.DeactivatePet(5, 17, _ct), Times.Exactly(2));
    }

    [Fact]
    public async Task ActivatePet_WhenRepeated_ReturnsSuccessAgain()
    {
        // Arrange
        _pets.Setup(x => x.ActivatePet(5, 17, _ct)).ReturnsAsync(1);

        // Act
        var first = await _service.ActivatePet(5, 17, _ct);
        var repeated = await _service.ActivatePet(5, 17, _ct);

        // Assert
        Assert.True(first.IsSuccess);
        Assert.True(repeated.IsSuccess);
        Assert.Equal(200, repeated.StatusCode);
        _pets.Verify(x => x.ActivatePet(5, 17, _ct), Times.Exactly(2));
    }

    [Fact]
    public async Task InsertPet_WhenForeignKeyIsViolated_ReturnsNotFound()
    {
        // Arrange
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync(new UserEntity { Id = 17 });
        var error = new PostgresException("Foreign key violation", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation);
        _pets.Setup(x => x.InsertPet(It.IsAny<PetEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.InsertPet(_pet, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal("No se encontró el propietario", result.Error);
    }

    [Fact]
    public async Task DeletePet_WhenForeignKeyIsViolated_ReturnsConflict()
    {
        // Arrange
        var error = new PostgresException("Foreign key violation", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation);
        _pets.Setup(x => x.DeletePet(5, 17, _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.DeletePet(5, 17, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(409, result.StatusCode);
        Assert.Equal("No se puede eliminar la mascota porque tiene registros asociados", result.Error);
    }

    [Fact]
    public async Task InsertPet_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync(new UserEntity { Id = 17 });
        var error = new InvalidOperationException();
        _pets.Setup(x => x.InsertPet(It.IsAny<PetEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.InsertPet(_pet, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task GetPets_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _pets.Setup(x => x.GetPets(17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetPets(17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task GetPet_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _pets.Setup(x => x.GetPet(5, 17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetPet(5, 17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task UpdatePet_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _pets.Setup(x => x.UpdatePet(It.IsAny<PetEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdatePet(5, _pet, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task DeletePet_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _pets.Setup(x => x.DeletePet(5, 17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeletePet(5, 17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task DeactivatePet_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _pets.Setup(x => x.DeactivatePet(5, 17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeactivatePet(5, 17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    [Fact]
    public async Task ActivatePet_WhenRepositoryThrows_PropagatesException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _pets.Setup(x => x.ActivatePet(5, 17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ActivatePet(5, 17, _ct));

        // Assert
        Assert.Same(error, exception);
    }

    private static void AssertMappedPet(PetEntity entity, Pet pet)
    {
        Assert.Equal(entity.Id, pet.Id);
        Assert.Equal(entity.UsuarioId, pet.UsuarioId);
        Assert.Equal(entity.Nombre, pet.Nombre);
        Assert.Equal((TipoMascota)entity.TipoMascota, pet.TipoMascota);
        Assert.Equal(entity.Raza, pet.Raza);
        Assert.Equal(entity.Edad, pet.Edad);
        Assert.Equal(entity.Activo, pet.Activo);
        Assert.Equal(entity.FechaCreacion, pet.FechaCreacion);
        Assert.Equal(entity.FechaActualizacion, pet.FechaActualizacion);
    }
}
