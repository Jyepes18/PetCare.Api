using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class CategoryService : ICategoryService
{
    private readonly ILogger<CategoryService> _logger;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IHostEnvironment _environment;

    public CategoryService(
        ILogger<CategoryService> logger,
        ICategoryRepository categoryRepository,
        IHostEnvironment environment)
    {
        _logger = logger;
        _categoryRepository = categoryRepository;
        _environment = environment;
    }

    public async Task<Result<string, int>> InsertCategory(Category category, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(category.Nombre))
                return Result<string, int>.Failure("El nombre de la categoría es obligatorio", 400);

            if (category.Nombre.Trim().Length > 100)
                return Result<string, int>.Failure("El nombre no puede superar los 100 caracteres", 400);

            bool existsCategory = await _categoryRepository.ExistsCategoryByName(category.Nombre.Trim(), null, ct);

            if (existsCategory)
                return Result<string, int>.Failure("Ya existe una categoría con este nombre", 409);

            CategoryEntity newCategory = new CategoryEntity()
            {
                Nombre = category.Nombre.Trim(),
                Descripcion = category.Descripcion?.Trim(),
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = null
            };

            int resultNewCategory = await _categoryRepository.InsertCategory(newCategory, ct);

            return resultNewCategory > 0
                ? Result<string, int>.Success("Categoría registrada correctamente", 201)
                : Result<string, int>.Failure("No se pudo registrar la categoría", 400);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation &&
            e.ConstraintName is "uq_categorias_nombre" or "uq_categorias_nombre_normalizado")
        {
            _logger.LogError(e, "Database conflict in InsertCategory");
            return Result<string, int>.Failure("Ya existe una categoría con este nombre", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to insert category :: InsertCategory");
            throw;
        }
    }

    public async Task<Result<IEnumerable<Category>, int>> GetCategories(bool? active, CancellationToken ct)
    {
        try
        {
            if (!_environment.IsDevelopment())
            {
                if (active == false)
                    return Result<IEnumerable<Category>, int>.Failure("Consulta no autorizada", 403);
                active = true;
            }

            IEnumerable<CategoryEntity> entities = await _categoryRepository.GetCategories(active, ct);
            List<Category> results = entities.Select(entity => new Category()
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Descripcion = entity.Descripcion,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion
            }).ToList();

            return Result<IEnumerable<Category>, int>.Success(results, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to get categories :: GetCategories");
            throw;
        }
    }

    public async Task<Result<Category, int>> GetCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            if (categoryId <= 0)
                return Result<Category, int>.Failure("Identificador inválido", 400);

            CategoryEntity? entity = await _categoryRepository.GetCategory(categoryId, ct);

            if (entity is null || (!_environment.IsDevelopment() && !entity.Activo))
                return Result<Category, int>.Failure("No se encontró la categoría", 404);

            Category result = new Category()
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Descripcion = entity.Descripcion,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion
            };

            return Result<Category, int>.Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to get category :: GetCategory");
            throw;
        }
    }

    public async Task<Result<string, int>> UpdateCategory(int categoryId, Category category, CancellationToken ct)
    {
        try
        {
            if (categoryId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            CategoryEntity? current = await _categoryRepository.GetCategory(categoryId, ct);

            if (current is null)
                return Result<string, int>.Failure("No se encontró la categoría", 404);

            if (string.IsNullOrWhiteSpace(category.Nombre))
                return Result<string, int>.Failure("El nombre de la categoría es obligatorio", 400);

            if (category.Nombre.Trim().Length > 100)
                return Result<string, int>.Failure("El nombre no puede superar los 100 caracteres", 400);

            bool existsCategory = await _categoryRepository.ExistsCategoryByName(category.Nombre.Trim(), categoryId, ct);

            if (existsCategory)
                return Result<string, int>.Failure("Ya existe una categoría con este nombre", 409);

            CategoryEntity updateCategory = new CategoryEntity()
            {
                Id = categoryId,
                Nombre = category.Nombre.Trim(),
                Descripcion = category.Descripcion?.Trim()
            };

            int resultUpdateCategory = await _categoryRepository.UpdateCategory(updateCategory, ct);

            return resultUpdateCategory > 0
                ? Result<string, int>.Success("Categoría actualizada correctamente", 200)
                : Result<string, int>.Failure("No se encontró la categoría", 404);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation &&
            e.ConstraintName is "uq_categorias_nombre" or "uq_categorias_nombre_normalizado")
        {
            _logger.LogError(e, "Database conflict in UpdateCategory");
            return Result<string, int>.Failure("Ya existe una categoría con este nombre", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to update category :: UpdateCategory");
            throw;
        }
    }

    public async Task<Result<string, int>> DeleteCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            if (categoryId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            CategoryEntity? current = await _categoryRepository.GetCategory(categoryId, ct);

            if (current is null)
                return Result<string, int>.Failure("No se encontró la categoría", 404);

            bool hasProviders = await _categoryRepository.HasProviders(categoryId, null, ct);

            if (hasProviders)
                return Result<string, int>.Failure("No se puede eliminar la categoría porque tiene prestadores asociados", 409);

            int resultDeleteCategory = await _categoryRepository.DeleteCategory(categoryId, ct);

            return resultDeleteCategory > 0
                ? Result<string, int>.Success("Categoría eliminada correctamente", 200)
                : Result<string, int>.Failure("No se encontró la categoría", 404);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogError(e, "Database conflict in DeleteCategory");
            return Result<string, int>.Failure("No se puede eliminar la categoría porque tiene prestadores asociados", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to delete category :: DeleteCategory");
            throw;
        }
    }

    public async Task<Result<string, int>> DeactivateCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            if (categoryId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            CategoryEntity? current = await _categoryRepository.GetCategory(categoryId, ct);

            if (current is null)
                return Result<string, int>.Failure("No se encontró la categoría", 404);

            if (!current.Activo)
                return Result<string, int>.Failure("La categoría ya está desactivada", 409);

            bool hasProviders = await _categoryRepository.HasProviders(categoryId, true, ct);

            if (hasProviders)
                return Result<string, int>.Failure("No se puede desactivar la categoría porque tiene prestadores activos asociados", 409);

            int resultDeactivateCategory = await _categoryRepository.DeactivateCategory(categoryId, ct);

            if (resultDeactivateCategory == 0)
            {
                current = await _categoryRepository.GetCategory(categoryId, ct);
                if (current is null)
                    return Result<string, int>.Failure("No se encontró la categoría", 404);
                if (await _categoryRepository.HasProviders(categoryId, true, ct))
                    return Result<string, int>.Failure("No se puede desactivar la categoría porque tiene prestadores activos asociados", 409);
            }

            return resultDeactivateCategory > 0
                ? Result<string, int>.Success("Categoría desactivada correctamente", 200)
                : Result<string, int>.Failure("No se pudo desactivar la categoría", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to deactivate category :: DeactivateCategory");
            throw;
        }
    }

    public async Task<Result<string, int>> ActivateCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            if (categoryId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            CategoryEntity? current = await _categoryRepository.GetCategory(categoryId, ct);

            if (current is null)
                return Result<string, int>.Failure("No se encontró la categoría", 404);

            if (current.Activo)
                return Result<string, int>.Failure("La categoría ya está activa", 409);

            int resultActivateCategory = await _categoryRepository.ActivateCategory(categoryId, ct);

            if (resultActivateCategory == 0)
            {
                current = await _categoryRepository.GetCategory(categoryId, ct);
                if (current is null)
                    return Result<string, int>.Failure("No se encontró la categoría", 404);
            }

            return resultActivateCategory > 0
                ? Result<string, int>.Success("Categoría activada correctamente", 200)
                : Result<string, int>.Failure("No se pudo activar la categoría", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to activate category :: ActivateCategory");
            throw;
        }
    }
}
