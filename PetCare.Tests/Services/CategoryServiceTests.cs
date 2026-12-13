using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Models;
using PetCare.Services.Services;

namespace PetCare.Tests.Services;

public class CategoryServiceTests : IDisposable
{
    private const string OversizedName = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private readonly Mock<ICategoryRepository> _categories = new(MockBehavior.Strict);
    private readonly Mock<IHostEnvironment> _environment = new();
    private readonly CancellationTokenSource _source = new();
    private readonly CancellationToken _ct;
    private readonly CategoryService _service;
    private readonly Category _category = new() { Nombre = " Paseo ", Activo = false, FechaCreacion = DateTime.UnixEpoch };
    private readonly CategoryEntity _existingCategory = new()
    {
        Id = 8, Nombre = "Paseo", Descripcion = "Actividad", Activo = true,
        FechaCreacion = DateTime.UnixEpoch, FechaActualizacion = DateTime.UtcNow
    };

    public CategoryServiceTests()
    {
        _ct = _source.Token;
        _environment.SetupGet(x => x.EnvironmentName).Returns("Development");
        _service = new CategoryService(Mock.Of<ILogger<CategoryService>>(), _categories.Object, _environment.Object);
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync(_existingCategory);
        _categories.Setup(x => x.ExistsCategoryByName("Paseo", null, _ct)).ReturnsAsync(false);
        _categories.Setup(x => x.ExistsCategoryByName("Paseo", 8, _ct)).ReturnsAsync(false);
        _categories.Setup(x => x.HasProviders(8, null, _ct)).ReturnsAsync(false);
        _categories.Setup(x => x.HasProviders(8, true, _ct)).ReturnsAsync(false);
    }

    public void Dispose() => _source.Dispose();

    [Fact]
    public async Task DeactivateCategory_WhenProviderBecomesActiveDuringWrite_ReturnsConflict()
    {
        // Arrange
        _categories.SetupSequence(x => x.HasProviders(8, true, _ct)).ReturnsAsync(false).ReturnsAsync(true);
        _categories.Setup(x => x.DeactivateCategory(8, _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.DeactivateCategory(8, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se puede desactivar la categoría porque tiene prestadores activos asociados", result.Error);
    }

    [Theory]
    [InlineData(" descripción ")]
    [InlineData(null)]
    public async Task InsertCategory_MapsTrimmedFieldsAndReturnsSuccess(string? description)
    {
        // Arrange
        _category.Descripcion = description;
        CategoryEntity? saved = null;
        _categories.Setup(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct))
            .Callback<CategoryEntity, CancellationToken>((entity, _) => saved = entity)
            .ReturnsAsync(42);

        // Act
        var result = await _service.InsertCategory(_category, _ct);

        // Assert
        Assert.Equal(201, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Categoría registrada correctamente", result.Value);
        Assert.NotNull(saved);
        Assert.Equal(0, saved.Id);
        Assert.Equal("Paseo", saved.Nombre);
        Assert.Equal(description?.Trim(), saved.Descripcion);
        Assert.True(saved.Activo);
        Assert.Equal(DateTimeKind.Utc, saved.FechaCreacion.Kind);
        Assert.NotEqual(DateTime.UnixEpoch, saved.FechaCreacion);
        Assert.Null(saved.FechaActualizacion);
        _categories.Verify(x => x.ExistsCategoryByName("Paseo", null, _ct), Times.Once);
        _categories.Verify(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(OversizedName)]
    public async Task InsertCategory_RejectsInvalidName(string? name)
    {
        // Arrange
        _category.Nombre = name!;

        // Act
        var result = await _service.InsertCategory(_category, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.Verify(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task InsertCategory_RejectsExistingNameIncludingInactive()
    {
        // Arrange
        _categories.Setup(x => x.ExistsCategoryByName("Paseo", null, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.InsertCategory(_category, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("Ya existe una categoría con este nombre", result.Error);
        _categories.Verify(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct), Times.Never);
    }

    [Theory]
    [InlineData("uq_categorias_nombre")]
    [InlineData("uq_categorias_nombre_normalizado")]
    public async Task InsertCategory_MapsUniqueNameViolation(string constraint)
    {
        // Arrange
        var error = new PostgresException("Duplicado", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation, constraintName: constraint);
        _categories.Setup(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.InsertCategory(_category, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("Ya existe una categoría con este nombre", result.Error);
    }

    [Fact]
    public async Task InsertCategory_WhenWriteAffectsNoRows_ReturnsFailure()
    {
        // Arrange
        _categories.Setup(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.InsertCategory(_category, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData(" descripción ")]
    [InlineData(null)]
    public async Task UpdateCategory_MapsTrimmedFieldsAndReturnsSuccess(string? description)
    {
        // Arrange
        _category.Descripcion = description;
        CategoryEntity? saved = null;
        _categories.Setup(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct))
            .Callback<CategoryEntity, CancellationToken>((entity, _) => saved = entity)
            .ReturnsAsync(1);

        // Act
        var result = await _service.UpdateCategory(8, _category, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Categoría actualizada correctamente", result.Value);
        Assert.NotNull(saved);
        Assert.Equal(8, saved.Id);
        Assert.Equal("Paseo", saved.Nombre);
        Assert.Equal(description?.Trim(), saved.Descripcion);
        _categories.Verify(x => x.ExistsCategoryByName("Paseo", 8, _ct), Times.Once);
        _categories.Verify(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(OversizedName)]
    public async Task UpdateCategory_RejectsInvalidName(string? name)
    {
        // Arrange
        _category.Nombre = name!;

        // Act
        var result = await _service.UpdateCategory(8, _category, _ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.Verify(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct), Times.Never);
    }

    [Fact]
    public async Task UpdateCategory_RejectsExistingNameIncludingInactive()
    {
        // Arrange
        _categories.Setup(x => x.ExistsCategoryByName("Paseo", 8, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.UpdateCategory(8, _category, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("Ya existe una categoría con este nombre", result.Error);
        _categories.Verify(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct), Times.Never);
    }

    [Theory]
    [InlineData("uq_categorias_nombre")]
    [InlineData("uq_categorias_nombre_normalizado")]
    public async Task UpdateCategory_MapsUniqueNameViolation(string constraint)
    {
        // Arrange
        var error = new PostgresException("Duplicado", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation, constraintName: constraint);
        _categories.Setup(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.UpdateCategory(8, _category, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("Ya existe una categoría con este nombre", result.Error);
    }

    [Fact]
    public async Task UpdateCategory_WhenWriteAffectsNoRows_ReturnsFailure()
    {
        // Arrange
        _categories.Setup(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.UpdateCategory(8, _category, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task InsertCategory_AcceptsHundredCharacterName()
    {
        // Arrange
        _category.Nombre = new string('a', 100);
        _categories.Setup(x => x.ExistsCategoryByName(_category.Nombre, null, _ct)).ReturnsAsync(false);
        _categories.Setup(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct)).ReturnsAsync(42);

        // Act
        var result = await _service.InsertCategory(_category, _ct);

        // Assert
        Assert.Equal(201, result.StatusCode);
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task GetCategories_ReturnsMappedCategoriesForRequestedState(bool? active)
    {
        // Arrange
        _existingCategory.Activo = active ?? true;
        _categories.Setup(x => x.GetCategories(active, _ct)).ReturnsAsync(new[] { _existingCategory });

        // Act
        var result = await _service.GetCategories(active, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        var category = Assert.Single(result.Value);
        Assert.Equal(_existingCategory.Id, category.Id);
        Assert.Equal(_existingCategory.Nombre, category.Nombre);
        Assert.Equal(_existingCategory.Descripcion, category.Descripcion);
        Assert.Equal(_existingCategory.Activo, category.Activo);
        Assert.Equal(_existingCategory.FechaCreacion, category.FechaCreacion);
        Assert.Equal(_existingCategory.FechaActualizacion, category.FechaActualizacion);
        _categories.Verify(x => x.GetCategories(active, _ct), Times.Once);
    }

    [Fact]
    public async Task GetCategories_ReturnsEmptyList()
    {
        // Arrange
        _categories.Setup(x => x.GetCategories(null, _ct)).ReturnsAsync(Array.Empty<CategoryEntity>());

        // Act
        var result = await _service.GetCategories(null, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetCategory_MapsCategory()
    {
        // Arrange
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync(_existingCategory);

        // Act
        var result = await _service.GetCategory(8, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal(_existingCategory.Id, result.Value.Id);
        Assert.Equal(_existingCategory.Nombre, result.Value.Nombre);
        Assert.Equal(_existingCategory.Descripcion, result.Value.Descripcion);
        Assert.Equal(_existingCategory.Activo, result.Value.Activo);
        Assert.Equal(_existingCategory.FechaCreacion, result.Value.FechaCreacion);
        Assert.Equal(_existingCategory.FechaActualizacion, result.Value.FechaActualizacion);
    }

    [Fact]
    public async Task GetCategories_PublicRequestDefaultsToActive()
    {
        // Arrange
        _environment.SetupGet(x => x.EnvironmentName).Returns("Production");
        _categories.Setup(x => x.GetCategories(true, _ct)).ReturnsAsync(Array.Empty<CategoryEntity>());

        // Act
        var result = await _service.GetCategories(null, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        _categories.Verify(x => x.GetCategories(true, _ct), Times.Once);
    }

    [Fact]
    public async Task GetCategories_PublicRequestForInactiveIsForbidden()
    {
        // Arrange
        _environment.SetupGet(x => x.EnvironmentName).Returns("Production");

        // Act
        var result = await _service.GetCategories(false, _ct);

        // Assert
        Assert.Equal(403, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetCategory_PublicRequestHidesInactiveCategory()
    {
        // Arrange
        _environment.SetupGet(x => x.EnvironmentName).Returns("Production");
        _existingCategory.Activo = false;

        // Act
        var result = await _service.GetCategory(8, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró la categoría", result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetCategory_RejectsInvalidId(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.GetCategory(id, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetCategory_WhenCategoryIsMissing_ReturnsNotFound()
    {
        // Arrange
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.GetCategory(8, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró la categoría", result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateCategory_RejectsInvalidId(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.UpdateCategory(id, _category, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateCategory_WhenCategoryIsMissing_ReturnsNotFound()
    {
        // Arrange
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.UpdateCategory(8, _category, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró la categoría", result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteCategory_RejectsInvalidId(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.DeleteCategory(id, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteCategory_WhenCategoryIsMissing_ReturnsNotFound()
    {
        // Arrange
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.DeleteCategory(8, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró la categoría", result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeactivateCategory_RejectsInvalidId(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.DeactivateCategory(id, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeactivateCategory_WhenCategoryIsMissing_ReturnsNotFound()
    {
        // Arrange
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.DeactivateCategory(8, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró la categoría", result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ActivateCategory_RejectsInvalidId(int id)
    {
        // Arrange
        CancellationToken ct = _ct;

        // Act
        var result = await _service.ActivateCategory(id, ct);

        // Assert
        Assert.Equal(400, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ActivateCategory_WhenCategoryIsMissing_ReturnsNotFound()
    {
        // Arrange
        _categories.Setup(x => x.GetCategory(8, _ct)).ReturnsAsync((CategoryEntity?)null);

        // Act
        var result = await _service.ActivateCategory(8, _ct);

        // Assert
        Assert.Equal(404, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se encontró la categoría", result.Error);
    }

    [Fact]
    public async Task DeleteCategory_WhenAllowed_ReturnsSuccess()
    {
        // Arrange
        _existingCategory.Activo = true;
        _categories.Setup(x => x.DeleteCategory(8, _ct)).ReturnsAsync(1);

        // Act
        var result = await _service.DeleteCategory(8, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Categoría eliminada correctamente", result.Value);
        _categories.Verify(x => x.DeleteCategory(8, _ct), Times.Once);
        _categories.Verify(x => x.HasProviders(8, null, _ct), Times.Once);
    }

    [Fact]
    public async Task DeleteCategory_WhenProvidersPreventChange_ReturnsConflict()
    {
        // Arrange
        _categories.Setup(x => x.HasProviders(8, null, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteCategory(8, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se puede eliminar la categoría porque tiene prestadores asociados", result.Error);
        _categories.Verify(x => x.DeleteCategory(8, _ct), Times.Never);
    }

    [Fact]
    public async Task DeactivateCategory_WhenAllowed_ReturnsSuccess()
    {
        // Arrange
        _existingCategory.Activo = true;
        _categories.Setup(x => x.DeactivateCategory(8, _ct)).ReturnsAsync(1);

        // Act
        var result = await _service.DeactivateCategory(8, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Categoría desactivada correctamente", result.Value);
        _categories.Verify(x => x.DeactivateCategory(8, _ct), Times.Once);
        _categories.Verify(x => x.HasProviders(8, true, _ct), Times.Once);
    }

    [Fact]
    public async Task DeactivateCategory_WhenProvidersPreventChange_ReturnsConflict()
    {
        // Arrange
        _categories.Setup(x => x.HasProviders(8, true, _ct)).ReturnsAsync(true);

        // Act
        var result = await _service.DeactivateCategory(8, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        Assert.Equal("No se puede desactivar la categoría porque tiene prestadores activos asociados", result.Error);
        _categories.Verify(x => x.DeactivateCategory(8, _ct), Times.Never);
    }

    [Fact]
    public async Task DeactivateCategory_RejectsRepeatedTransition()
    {
        // Arrange
        _existingCategory.Activo = false;

        // Act
        var result = await _service.DeactivateCategory(8, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.Verify(x => x.DeactivateCategory(8, _ct), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeactivateCategory_DistinguishesConcurrentDeletionFromConflict(bool deleted)
    {
        // Arrange
        _existingCategory.Activo = true;
        _categories.SetupSequence(x => x.GetCategory(8, _ct))
            .ReturnsAsync(_existingCategory)
            .ReturnsAsync(deleted ? null : _existingCategory);
        _categories.Setup(x => x.DeactivateCategory(8, _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.DeactivateCategory(8, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(deleted ? 404 : 409, result.StatusCode);
    }

    [Fact]
    public async Task ActivateCategory_WhenAllowed_ReturnsSuccess()
    {
        // Arrange
        _existingCategory.Activo = false;
        _categories.Setup(x => x.ActivateCategory(8, _ct)).ReturnsAsync(1);

        // Act
        var result = await _service.ActivateCategory(8, _ct);

        // Assert
        Assert.Equal(200, result.StatusCode);
        Assert.True(result.IsSuccess);
        Assert.Equal("Categoría activada correctamente", result.Value);
        _categories.Verify(x => x.ActivateCategory(8, _ct), Times.Once);
    }

    [Fact]
    public async Task ActivateCategory_RejectsRepeatedTransition()
    {
        // Arrange
        _existingCategory.Activo = true;

        // Act
        var result = await _service.ActivateCategory(8, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
        _categories.Verify(x => x.ActivateCategory(8, _ct), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ActivateCategory_DistinguishesConcurrentDeletionFromConflict(bool deleted)
    {
        // Arrange
        _existingCategory.Activo = false;
        _categories.SetupSequence(x => x.GetCategory(8, _ct))
            .ReturnsAsync(_existingCategory)
            .ReturnsAsync(deleted ? null : _existingCategory);
        _categories.Setup(x => x.ActivateCategory(8, _ct)).ReturnsAsync(0);

        // Act
        var result = await _service.ActivateCategory(8, _ct);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(deleted ? 404 : 409, result.StatusCode);
    }

    [Fact]
    public async Task DeleteCategory_WhenForeignKeyBlocksDeletion_ReturnsConflict()
    {
        // Arrange
        var error = new PostgresException("FK", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation);
        _categories.Setup(x => x.DeleteCategory(8, _ct)).ThrowsAsync(error);

        // Act
        var result = await _service.DeleteCategory(8, _ct);

        // Assert
        Assert.Equal(409, result.StatusCode);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task InsertCategory_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _categories.Setup(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.InsertCategory(_category, _ct));

        // Assert
        Assert.Same(error, exception);
        _categories.Verify(x => x.InsertCategory(It.IsAny<CategoryEntity>(), _ct), Times.Once);
    }

    [Fact]
    public async Task GetCategories_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _categories.Setup(x => x.GetCategories(null, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.GetCategories(null, _ct));

        // Assert
        Assert.Same(error, exception);
        _categories.Verify(x => x.GetCategories(null, _ct), Times.Once);
    }

    [Fact]
    public async Task GetCategory_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _categories.Setup(x => x.GetCategory(8, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.GetCategory(8, _ct));

        // Assert
        Assert.Same(error, exception);
        _categories.Verify(x => x.GetCategory(8, _ct), Times.Once);
    }

    [Fact]
    public async Task UpdateCategory_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _categories.Setup(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateCategory(8, _category, _ct));

        // Assert
        Assert.Same(error, exception);
        _categories.Verify(x => x.UpdateCategory(It.IsAny<CategoryEntity>(), _ct), Times.Once);
    }

    [Fact]
    public async Task DeleteCategory_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _categories.Setup(x => x.DeleteCategory(8, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteCategory(8, _ct));

        // Assert
        Assert.Same(error, exception);
        _categories.Verify(x => x.DeleteCategory(8, _ct), Times.Once);
    }

    [Fact]
    public async Task DeactivateCategory_PropagatesUnexpectedException()
    {
        // Arrange
        var error = new InvalidOperationException();
        _categories.Setup(x => x.DeactivateCategory(8, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeactivateCategory(8, _ct));

        // Assert
        Assert.Same(error, exception);
        _categories.Verify(x => x.DeactivateCategory(8, _ct), Times.Once);
    }

    [Fact]
    public async Task ActivateCategory_PropagatesUnexpectedException()
    {
        // Arrange
        _existingCategory.Activo = false;
        var error = new InvalidOperationException();
        _categories.Setup(x => x.ActivateCategory(8, _ct)).ThrowsAsync(error);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.ActivateCategory(8, _ct));

        // Assert
        Assert.Same(error, exception);
        _categories.Verify(x => x.ActivateCategory(8, _ct), Times.Once);
    }
}
