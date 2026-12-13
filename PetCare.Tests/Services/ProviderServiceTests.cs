using Microsoft.Extensions.Logging;
using Moq;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Models;
using PetCare.Services.Services;

namespace PetCare.Tests.Services;

public class ProviderServiceTests : IDisposable
{
    private readonly Mock<IProviderRepository> _providers = new(MockBehavior.Strict);
    private readonly Mock<ICategoryRepository> _categories = new(MockBehavior.Strict);
    private readonly Mock<IUserRepository> _users = new(MockBehavior.Strict);
    private readonly CancellationTokenSource _source = new();
    private readonly CancellationToken _ct;
    private readonly ProviderService _service;
    private readonly Provider _provider = new()
    {
        Id = 99, UsuarioId = 17, CategoriaId = 8, NombreNegocio = " Huellitas ", Telefono = " 300 ",
        Descripcion = " Servicios ", Activo = false, FechaCreacion = DateTime.UnixEpoch,
        NombreUsuario = "Entrada", NombreCategoria = "Entrada"
    };
    private readonly ProviderEntity _existingProvider = new()
    {
        Id = 41, UsuarioId = 17, CategoriaId = 8, NombreNegocio = "Huellitas", Telefono = "300",
        Direccion = "Calle 8", Descripcion = "Servicios", NombreUsuario = "Ana", NombreCategoria = "Paseo",
        FechaCreacion = DateTime.UnixEpoch, FechaActualizacion = DateTime.UtcNow
    };
    private readonly UserEntity _existingUser = new() { Id = 17, Activo = true, TipoUsuario = 2 };
    private readonly CategoryEntity _existingCategory = new() { Id = 8, Activo = true };

    public ProviderServiceTests()
    {
        _ct = _source.Token;
        _service = new ProviderService(Mock.Of<ILogger<ProviderService>>(), _providers.Object, _users.Object, _categories.Object);
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync(_existingUser);
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync(_existingCategory);
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync(_existingProvider);
        _providers.Setup(x => x.HasServices(41, _ct)).ReturnsAsync(false);
        _providers.Setup(x => x.HasReservations(41, _ct)).ReturnsAsync(false);
        _providers.Setup(x => x.HasAvailabilities(41, _ct)).ReturnsAsync(false);
        _providers.Setup(x => x.HasActiveReservations(41, _ct)).ReturnsAsync(false);
    }

    public void Dispose() => _source.Dispose();

    [Fact]
    public async Task DeleteProvider_BlocksWriteWhenRelationshipIsUnknown()
    {
        // Arrange
        _providers.Setup(x => x.HasServices(41, _ct)).ThrowsAsync(new System.Data.ConstraintException());

        // Act
        var result = await _service.DeleteProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se pueden verificar los registros asociados al prestador", result.Error);
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Never);
    }

    [Fact]
    public async Task DeactivateProvider_BlocksWriteWhenRelationshipIsUnknown()
    {
        // Arrange
        _providers.Setup(x => x.HasActiveReservations(41, _ct)).ThrowsAsync(new System.Data.ConstraintException());

        // Act
        var result = await _service.DeactivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se pueden verificar las reservas del prestador", result.Error);
        _providers.Verify(x => x.DeactivateProvider(41, 17, _ct), Times.Never);
    }

    [Theory]
    [InlineData(false, 2, 409)]
    [InlineData(true, 1, 403)]
    public async Task InsertProvider_RechecksAccountIfConcurrentChangePreventsInsert(bool active, int type, int status)
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _users.SetupSequence(x => x.GetUserById(17, _ct))
            .ReturnsAsync(_existingUser)
            .ReturnsAsync(new UserEntity { Id = 17, Activo = active, TipoUsuario = type });
        _providers.Setup(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(status, result.StatusCode);
        _users.Verify(x => x.GetUserById(17, _ct), Times.Exactly(2));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InsertProvider_RechecksCategoryIfConcurrentChangePreventsWrite(bool removed)
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _categories.SetupSequence(x => x.GetCategory(8, _ct))
            .ReturnsAsync(_existingCategory)
            .ReturnsAsync(removed ? null : new CategoryEntity { Id = 8, Activo = false });
        _providers.Setup(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(removed ? 404 : 409, result.StatusCode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdateProvider_RechecksCategoryIfConcurrentChangePreventsWrite(bool removed)
    {
        // Arrange
        _categories.SetupSequence(x => x.GetCategory(8, _ct))
            .ReturnsAsync(_existingCategory)
            .ReturnsAsync(removed ? null : new CategoryEntity { Id = 8, Activo = false });
        _providers.Setup(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(removed ? 404 : 409, result.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" Calle 8 ")]
    public async Task InsertProvider_MapsValidatedFieldsAndUsesAuthorizedIds(string? address)
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _provider.Direccion = address;
        _provider.UsuarioId = 17;
        ProviderEntity? saved = null;
        _providers.Setup(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct))
            .Callback<ProviderEntity, CancellationToken>((entity, _) => saved = entity)
            .ReturnsAsync(41);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(201, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Prestador registrado correctamente", result.Value);
        Assert.NotNull(saved);
        Assert.Equal(0, saved.Id);
        Assert.Equal(17, saved.UsuarioId);
        Assert.Equal(8, saved.CategoriaId);
        Assert.Equal("Huellitas", saved.NombreNegocio);
        Assert.Equal("300", saved.Telefono);
        Assert.Equal(address?.Trim(), saved.Direccion);
        Assert.Equal("Servicios", saved.Descripcion);
        Assert.Null(saved.NombreCategoria);
        Assert.Null(saved.NombreUsuario);
        Assert.True(saved.Activo);
        Assert.Equal(DateTimeKind.Utc, saved.FechaCreacion.Kind);
        Assert.NotEqual(DateTime.UnixEpoch, saved.FechaCreacion);
        Assert.Null(saved.FechaActualizacion);
        _users.Verify(x => x.GetUserById(17, _ct), Times.Once);
        _users.VerifyNoOtherCalls();
        _categories.Verify(x => x.GetCategory(8, _ct), Times.Once);
        _providers.Verify(x => x.GetProviderByUserId(17, _ct), Times.Once);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Once);
    }

    [Theory]
    [InlineData(0, 20, 0, "Paseos")]
    [InlineData(151, 20, 0, "Paseos")]
    [InlineData(1, 0, 0, "Paseos")]
    [InlineData(1, 21, 0, "Paseos")]
    [InlineData(1, 20, 251, "Paseos")]
    [InlineData(1, 20, 0, "")]
    [InlineData(1, 20, 0, "   ")]
    public async Task InsertProvider_ValidatesBusinessFields(int nameLength, int phoneLength, int addressLength, string description)
    {
        // Arrange
        _provider.NombreNegocio = new string('a', nameLength);
        _provider.Telefono = new string('1', phoneLength);
        _provider.Direccion = new string('x', addressLength);
        _provider.Descripcion = description;

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InsertProvider_RejectsInvalidCategoryId(int id)
    {
        // Arrange
        _provider.CategoriaId = id;

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task InsertProvider_HandlesForeignKeyViolation()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        var error = new PostgresException("FK", "ERROR", "ERROR",
            PostgresErrorCodes.ForeignKeyViolation, constraintName: "fk_prestadores_categorias");
        _providers.Setup(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task InsertProvider_WhenWriteReturnsZero_ReturnsFailure()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _providers.Setup(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" Calle 8 ")]
    public async Task UpdateProvider_MapsValidatedFieldsAndUsesAuthorizedIds(string? address)
    {
        // Arrange
        _provider.Direccion = address;
        _provider.UsuarioId = 900;
        ProviderEntity? saved = null;
        _providers.Setup(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct))
            .Callback<ProviderEntity, CancellationToken>((entity, _) => saved = entity)
            .ReturnsAsync(1);

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Prestador actualizado correctamente", result.Value);
        Assert.NotNull(saved);
        Assert.Equal(41, saved.Id);
        Assert.Equal(17, saved.UsuarioId);
        Assert.Equal(8, saved.CategoriaId);
        Assert.Equal("Huellitas", saved.NombreNegocio);
        Assert.Equal("300", saved.Telefono);
        Assert.Equal(address?.Trim(), saved.Direccion);
        Assert.Equal("Servicios", saved.Descripcion);
        Assert.Null(saved.NombreCategoria);
        Assert.Null(saved.NombreUsuario);
        _categories.Verify(x => x.GetCategory(8, _ct), Times.Once);
        _providers.Verify(x => x.GetProviderByUserId(17, _ct), Times.Once);
        _providers.Verify(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct), Times.Once);
    }

    [Theory]
    [InlineData(0, 20, 0, "Paseos")]
    [InlineData(151, 20, 0, "Paseos")]
    [InlineData(1, 0, 0, "Paseos")]
    [InlineData(1, 21, 0, "Paseos")]
    [InlineData(1, 20, 251, "Paseos")]
    [InlineData(1, 20, 0, "")]
    [InlineData(1, 20, 0, "   ")]
    public async Task UpdateProvider_ValidatesBusinessFields(int nameLength, int phoneLength, int addressLength, string description)
    {
        // Arrange
        _provider.NombreNegocio = new string('a', nameLength);
        _provider.Telefono = new string('1', phoneLength);
        _provider.Direccion = new string('x', addressLength);
        _provider.Descripcion = description;

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateProvider_RejectsInvalidCategoryId(int id)
    {
        // Arrange
        _provider.CategoriaId = id;

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task UpdateProvider_HandlesForeignKeyViolation()
    {
        // Arrange
        var error = new PostgresException("FK", "ERROR", "ERROR",
            PostgresErrorCodes.ForeignKeyViolation, constraintName: "fk_prestadores_categorias");
        _providers.Setup(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateProvider_WhenWriteReturnsZero_ReturnsFailure()
    {
        // Arrange
        _providers.Setup(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InsertProvider_RejectsInvalidUserId(int id)
    {
        // Arrange
        _provider.UsuarioId = id;

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _users.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InsertProvider_RejectsExistingProfileInEitherState(bool active)
    {
        // Arrange
        _existingProvider.Activo = active;

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("El usuario ya tiene un perfil de prestador registrado", result.Error);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task InsertProvider_HandlesConcurrentDuplicateProfile()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        var error = new PostgresException("Duplicado", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation,
            constraintName: "uq_prestadores_usuarioid");
        _providers.Setup(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("El usuario ya tiene un perfil de prestador registrado", result.Error);
    }

    [Fact]
    public async Task InsertProvider_RejectsMissingCategory()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task InsertProvider_RejectsInactiveCategory()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _existingCategory.Activo = false;

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task InsertProvider_RejectsMissingUser()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task InsertProvider_RejectsInactiveUser()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _existingUser.Activo = false;

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task InsertProvider_RejectsCustomerAccount()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        _existingUser.TipoUsuario = 1;

        // Act
        var result = await _service.InsertProvider(_provider, _ct);

        // Assert
        Assert.Equal(403, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task UpdateProvider_RejectsMissingCategory()
    {
        // Arrange
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task UpdateProvider_RejectsInactiveCategory()
    {
        // Arrange
        _existingCategory.Activo = false;

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task ActivateProvider_RejectsMissingCategory()
    {
        // Arrange
        _existingProvider.Activo = false;
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Never);
    }

    [Fact]
    public async Task ActivateProvider_RejectsInactiveCategory()
    {
        // Arrange
        _existingProvider.Activo = false;
        _existingCategory.Activo = false;

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Never);
    }

    [Fact]
    public async Task ActivateProvider_RejectsMissingUser()
    {
        // Arrange
        _existingProvider.Activo = false;
        _users.Setup(x => x.GetUserById(17, _ct)).ReturnsAsync((UserEntity?)null);

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Never);
    }

    [Fact]
    public async Task ActivateProvider_RejectsInactiveUser()
    {
        // Arrange
        _existingProvider.Activo = false;
        _existingUser.Activo = false;

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Never);
    }

    [Fact]
    public async Task ActivateProvider_RejectsCustomerAccount()
    {
        // Arrange
        _existingProvider.Activo = false;
        _existingUser.TipoUsuario = 1;

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(403, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Never);
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData(8, " Huellitas ", true)]
    [InlineData(8, "", false)]
    [InlineData(null, "  ", true)]
    [InlineData(null, "Huellitas", null)]
    public async Task GetProviders_NormalizesAndForwardsFilters(int? categoryId, string? name, bool? active)
    {
        // Arrange
        string? expectedName = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        _providers.Setup(x => x.GetProviders(categoryId, expectedName, active, _ct)).ReturnsAsync(new[] { _existingProvider });

        // Act
        var result = await _service.GetProviders(categoryId, name, active, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Provider profile = Assert.Single(result.Value);
        Assert.Equal(_existingProvider.Id, profile.Id);
        Assert.Equal(_existingProvider.UsuarioId, profile.UsuarioId);
        Assert.Equal(_existingProvider.CategoriaId, profile.CategoriaId);
        Assert.Equal(_existingProvider.NombreNegocio, profile.NombreNegocio);
        Assert.Equal(_existingProvider.Telefono, profile.Telefono);
        Assert.Equal(_existingProvider.Direccion, profile.Direccion);
        Assert.Equal(_existingProvider.Descripcion, profile.Descripcion);
        Assert.Equal(_existingProvider.Activo, profile.Activo);
        Assert.Equal(_existingProvider.FechaCreacion, profile.FechaCreacion);
        Assert.Equal(_existingProvider.FechaActualizacion, profile.FechaActualizacion);
        Assert.Equal(_existingProvider.NombreCategoria, profile.NombreCategoria);
        Assert.Equal(_existingProvider.NombreUsuario, profile.NombreUsuario);
        _providers.Verify(x => x.GetProviders(categoryId, expectedName, active, _ct), Times.Once);
    }

    [Fact]
    public async Task GetProviders_ReturnsEmptyList()
    {
        // Arrange
        _providers.Setup(x => x.GetProviders(8, null, null, _ct)).ReturnsAsync(Array.Empty<ProviderEntity>());

        // Act
        var result = await _service.GetProviders(8, null, null, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetProviders_RejectsInvalidCategoryFilter(int id)
    {
        // Arrange
        int? categoryId = id;

        // Act
        var result = await _service.GetProviders(categoryId, null, null, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetProvider_ReturnsMappedProfile()
    {
        // Arrange
        _providers.Setup(x => x.GetProvider(41, _ct)).ReturnsAsync(_existingProvider);

        // Act
        var result = await _service.GetProvider(41, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal(_existingProvider.Id, result.Value.Id);
        Assert.Equal(_existingProvider.UsuarioId, result.Value.UsuarioId);
        Assert.Equal(_existingProvider.CategoriaId, result.Value.CategoriaId);
        Assert.Equal(_existingProvider.NombreNegocio, result.Value.NombreNegocio);
        Assert.Equal(_existingProvider.Telefono, result.Value.Telefono);
        Assert.Equal(_existingProvider.Direccion, result.Value.Direccion);
        Assert.Equal(_existingProvider.Descripcion, result.Value.Descripcion);
        Assert.Equal(_existingProvider.Activo, result.Value.Activo);
        Assert.Equal(_existingProvider.FechaCreacion, result.Value.FechaCreacion);
        Assert.Equal(_existingProvider.FechaActualizacion, result.Value.FechaActualizacion);
        Assert.Equal(_existingProvider.NombreCategoria, result.Value.NombreCategoria);
        Assert.Equal(_existingProvider.NombreUsuario, result.Value.NombreUsuario);
        _providers.Verify(x => x.GetProvider(41, _ct), Times.Once);
    }

    [Fact]
    public async Task GetProvider_WhenNoVisibleProfile_ReturnsNotFound()
    {
        // Arrange
        _providers.Setup(x => x.GetProvider(41, _ct)).ReturnsAsync((ProviderEntity?)null);

        // Act
        var result = await _service.GetProvider(41, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró el prestador", result.Error);
    }

    [Fact]
    public async Task GetProviderByUserId_ReturnsMappedProfile()
    {
        // Arrange
        _existingProvider.Activo = false;
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync(_existingProvider);

        // Act
        var result = await _service.GetProviderByUserId(17, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal(_existingProvider.Id, result.Value.Id);
        Assert.Equal(_existingProvider.UsuarioId, result.Value.UsuarioId);
        Assert.Equal(_existingProvider.CategoriaId, result.Value.CategoriaId);
        Assert.Equal(_existingProvider.NombreNegocio, result.Value.NombreNegocio);
        Assert.Equal(_existingProvider.Telefono, result.Value.Telefono);
        Assert.Equal(_existingProvider.Direccion, result.Value.Direccion);
        Assert.Equal(_existingProvider.Descripcion, result.Value.Descripcion);
        Assert.Equal(_existingProvider.Activo, result.Value.Activo);
        Assert.Equal(_existingProvider.FechaCreacion, result.Value.FechaCreacion);
        Assert.Equal(_existingProvider.FechaActualizacion, result.Value.FechaActualizacion);
        Assert.Equal(_existingProvider.NombreCategoria, result.Value.NombreCategoria);
        Assert.Equal(_existingProvider.NombreUsuario, result.Value.NombreUsuario);
        _providers.Verify(x => x.GetProviderByUserId(17, _ct), Times.Once);
    }

    [Fact]
    public async Task GetProviderByUserId_WhenNoVisibleProfile_ReturnsNotFound()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);

        // Act
        var result = await _service.GetProviderByUserId(17, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró el prestador", result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetProvider_RejectsInvalidIdentifiers(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.GetProvider(id, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetProviderByUserId_RejectsInvalidIdentifiers(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.GetProviderByUserId(id, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, 17)]
    [InlineData(-1, 17)]
    [InlineData(41, 0)]
    [InlineData(41, -1)]
    public async Task UpdateProvider_RejectsInvalidIdentifiers(int id, int userId)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.UpdateProvider(id, userId, _provider, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdateProvider_RequiresMatchingOwnerProfile(bool missing)
    {
        // Arrange
        ProviderEntity? profile = missing ? null : new ProviderEntity { Id = 99, UsuarioId = 17 };
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync(profile);

        // Act
        var result = await _service.UpdateProvider(41, 17, _provider, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró el prestador", result.Error);
        _providers.Verify(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct), Times.Never);
    }

    [Theory]
    [InlineData(0, 17)]
    [InlineData(-1, 17)]
    [InlineData(41, 0)]
    [InlineData(41, -1)]
    public async Task DeleteProvider_RejectsInvalidIdentifiers(int id, int userId)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.DeleteProvider(id, userId, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteProvider_RequiresMatchingOwnerProfile(bool missing)
    {
        // Arrange
        ProviderEntity? profile = missing ? null : new ProviderEntity { Id = 99, UsuarioId = 17 };
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync(profile);

        // Act
        var result = await _service.DeleteProvider(41, 17, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró el prestador", result.Error);
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Never);
    }

    [Theory]
    [InlineData(0, 17)]
    [InlineData(-1, 17)]
    [InlineData(41, 0)]
    [InlineData(41, -1)]
    public async Task DeactivateProvider_RejectsInvalidIdentifiers(int id, int userId)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.DeactivateProvider(id, userId, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeactivateProvider_RequiresMatchingOwnerProfile(bool missing)
    {
        // Arrange
        ProviderEntity? profile = missing ? null : new ProviderEntity { Id = 99, UsuarioId = 17 };
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync(profile);

        // Act
        var result = await _service.DeactivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró el prestador", result.Error);
        _providers.Verify(x => x.DeactivateProvider(41, 17, _ct), Times.Never);
    }

    [Theory]
    [InlineData(0, 17)]
    [InlineData(-1, 17)]
    [InlineData(41, 0)]
    [InlineData(41, -1)]
    public async Task ActivateProvider_RejectsInvalidIdentifiers(int id, int userId)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.ActivateProvider(id, userId, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ActivateProvider_RequiresMatchingOwnerProfile(bool missing)
    {
        // Arrange
        ProviderEntity? profile = missing ? null : new ProviderEntity { Id = 99, UsuarioId = 17 };
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync(profile);

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró el prestador", result.Error);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Never);
    }

    [Fact]
    public async Task DeleteProvider_WhenAllowed_ReturnsSuccess()
    {
        // Arrange
        _providers.Setup(x => x.DeleteProvider(41, 17, _ct)).ReturnsAsync(1);

        // Act
        var result = await _service.DeleteProvider(41, 17, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Prestador eliminado correctamente", result.Value);
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Once);
        _users.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeactivateProvider_WhenAllowed_ReturnsSuccess()
    {
        // Arrange
        _providers.Setup(x => x.DeactivateProvider(41, 17, _ct)).ReturnsAsync(1);

        // Act
        var result = await _service.DeactivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Prestador desactivado correctamente", result.Value);
        _providers.Verify(x => x.DeactivateProvider(41, 17, _ct), Times.Once);
        _users.VerifyNoOtherCalls();
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Never);
    }

    [Fact]
    public async Task DeactivateProvider_RejectsRepeatedTransition()
    {
        // Arrange
        _existingProvider.Activo = false;

        // Act
        var result = await _service.DeactivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.DeactivateProvider(41, 17, _ct), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeactivateProvider_DistinguishesLostOwnershipFromStateConflict(bool deleted)
    {
        // Arrange
        _providers.SetupSequence(x => x.GetProviderByUserId(17, _ct))
            .ReturnsAsync(_existingProvider)
            .ReturnsAsync(deleted ? null : _existingProvider);
        _providers.Setup(x => x.DeactivateProvider(41, 17, _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.DeactivateProvider(41, 17, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(deleted ? 404 : 409, result.StatusCode);
    }

    [Fact]
    public async Task ActivateProvider_WhenAllowed_ReturnsSuccess()
    {
        // Arrange
        _existingProvider.Activo = false;
        _providers.Setup(x => x.ActivateProvider(41, 17, _ct)).ReturnsAsync(1);

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Prestador activado correctamente", result.Value);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Once);
    }

    [Fact]
    public async Task ActivateProvider_RejectsRepeatedTransition()
    {
        // Arrange
        _existingProvider.Activo = true;

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ActivateProvider_DistinguishesLostOwnershipFromStateConflict(bool deleted)
    {
        // Arrange
        _existingProvider.Activo = false;
        _providers.SetupSequence(x => x.GetProviderByUserId(17, _ct))
            .ReturnsAsync(_existingProvider)
            .ReturnsAsync(deleted ? null : _existingProvider);
        _providers.Setup(x => x.ActivateProvider(41, 17, _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.ActivateProvider(41, 17, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(deleted ? 404 : 409, result.StatusCode);
    }

    [Fact]
    public async Task DeleteProvider_HasServices_ReturnsConflict()
    {
        // Arrange
        _providers.Setup(x => x.HasServices(41, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se puede eliminar el prestador porque tiene registros asociados. Debe desactivarlo", result.Error);
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Never);
        _providers.Verify(x => x.HasServices(41, _ct), Times.Once);
    }

    [Fact]
    public async Task DeleteProvider_HasReservations_ReturnsConflict()
    {
        // Arrange
        _providers.Setup(x => x.HasReservations(41, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se puede eliminar el prestador porque tiene registros asociados. Debe desactivarlo", result.Error);
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Never);
        _providers.Verify(x => x.HasReservations(41, _ct), Times.Once);
    }

    [Fact]
    public async Task DeleteProvider_HasAvailabilities_ReturnsConflict()
    {
        // Arrange
        _providers.Setup(x => x.HasAvailabilities(41, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se puede eliminar el prestador porque tiene registros asociados. Debe desactivarlo", result.Error);
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Never);
        _providers.Verify(x => x.HasAvailabilities(41, _ct), Times.Once);
    }

    [Fact]
    public async Task DeactivateProvider_HasActiveReservations_ReturnsConflict()
    {
        // Arrange
        _providers.Setup(x => x.HasActiveReservations(41, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.DeactivateProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se puede desactivar el prestador porque tiene reservas pendientes o confirmadas", result.Error);
        _providers.Verify(x => x.DeactivateProvider(41, 17, _ct), Times.Never);
        _providers.Verify(x => x.HasActiveReservations(41, _ct), Times.Once);
    }

    [Fact]
    public async Task DeleteProvider_WhenDeleteViolatesForeignKey_ReturnsConflict()
    {
        // Arrange
        var error = new PostgresException("FK", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation);
        _providers.Setup(x => x.DeleteProvider(41, 17, _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.DeleteProvider(41, 17, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task InsertProvider_PropagatesUnexpectedException()
    {
        // Arrange
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ReturnsAsync((ProviderEntity?)null);
        var error = new InvalidOperationException();
        _providers.Setup(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.InsertProvider(_provider, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.InsertProvider(It.IsAny<ProviderEntity>(), _ct), Times.Once);
    }

    [Fact]
    public async Task GetProviders_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _providers.Setup(x => x.GetProviders(8, null, null, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.GetProviders(8, null, null, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.GetProviders(8, null, null, _ct), Times.Once);
    }

    [Fact]
    public async Task GetProvider_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _providers.Setup(x => x.GetProvider(41, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.GetProvider(41, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.GetProvider(41, _ct), Times.Once);
    }

    [Fact]
    public async Task GetProviderByUserId_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _providers.Setup(x => x.GetProviderByUserId(17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.GetProviderByUserId(17, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.GetProviderByUserId(17, _ct), Times.Once);
    }

    [Fact]
    public async Task UpdateProvider_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _providers.Setup(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateProvider(41, 17, _provider, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.UpdateProvider(It.IsAny<ProviderEntity>(), _ct), Times.Once);
    }

    [Fact]
    public async Task DeleteProvider_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _providers.Setup(x => x.DeleteProvider(41, 17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteProvider(41, 17, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.DeleteProvider(41, 17, _ct), Times.Once);
    }

    [Fact]
    public async Task DeactivateProvider_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _providers.Setup(x => x.DeactivateProvider(41, 17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeactivateProvider(41, 17, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.DeactivateProvider(41, 17, _ct), Times.Once);
    }

    [Fact]
    public async Task ActivateProvider_PropagatesUnexpectedException()
    {
        // Arrange
        _existingProvider.Activo = false;
        var error = new InvalidOperationException();
        _providers.Setup(x => x.ActivateProvider(41, 17, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.ActivateProvider(41, 17, _ct));

        // Assert
        Assert.Same(error, exception);
        _providers.Verify(x => x.ActivateProvider(41, 17, _ct), Times.Once);
    }
}
