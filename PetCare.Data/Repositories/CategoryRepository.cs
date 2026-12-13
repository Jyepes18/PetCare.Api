using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ILogger<CategoryRepository> _logger;
    private readonly IPetCareClient _petCareClient;

    public CategoryRepository(ILogger<CategoryRepository> logger, IPetCareClient petCareClient)
    {
        _logger = logger;
        _petCareClient = petCareClient;
    }

    public async Task<int> InsertCategory(CategoryEntity categoryEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                INSERT INTO public.categorias
                    (nombre, descripcion, activo, fechacreacion, fechaactualizacion)
                VALUES (@Nombre, @Descripcion, @Activo, @FechaCreacion, @FechaActualizacion)
                RETURNING id
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<int>(
                new CommandDefinition(sql, new
                {
                    Nombre = categoryEntity.Nombre,
                    Descripcion = categoryEntity.Descripcion,
                    Activo = categoryEntity.Activo,
                    FechaCreacion = categoryEntity.FechaCreacion,
                    FechaActualizacion = categoryEntity.FechaActualizacion
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<IEnumerable<CategoryEntity>> GetCategories(bool? active, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT id, nombre, descripcion, activo, fechacreacion, fechaactualizacion
                FROM public.categorias
                WHERE CAST(@Activo AS BOOLEAN) IS NULL OR activo = @Activo
                ORDER BY nombre ASC
                """;

            var result = await _petCareClient.Connection.QueryAsync<CategoryEntity>(
                new CommandDefinition(sql, new
                {
                    Activo = active
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<CategoryEntity?> GetCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT id, nombre, descripcion, activo, fechacreacion, fechaactualizacion
                FROM public.categorias
                WHERE id = @Id
                """;

            var result = await _petCareClient.Connection.QuerySingleOrDefaultAsync<CategoryEntity>(
                new CommandDefinition(sql, new
                {
                    Id = categoryId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> UpdateCategory(CategoryEntity categoryEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.categorias
                SET nombre = @Nombre,
                    descripcion = @Descripcion,
                    fechaactualizacion = NOW()
                WHERE id = @Id
                """;

            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = categoryEntity.Id,
                    Nombre = categoryEntity.Nombre,
                    Descripcion = categoryEntity.Descripcion
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> DeleteCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                DELETE FROM public.categorias
                WHERE id = @Id
                """;

            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = categoryId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> DeactivateCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            const string lockSql = """
                SELECT id FROM public.categorias WHERE id = @Id FOR UPDATE
                """;
            const string sql = """
                UPDATE public.categorias
                SET activo = FALSE, fechaactualizacion = NOW()
                WHERE id = @Id AND activo = TRUE
                  AND NOT EXISTS (SELECT 1 FROM public.prestadores WHERE categoriaid = @Id AND activo)
                """;

            // A separate statement after the lock sees providers committed while waiting.
            await using NpgsqlTransaction transaction = await _petCareClient.Connection.BeginTransactionAsync(
                System.Data.IsolationLevel.ReadCommitted, ct);
            await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(lockSql, new { Id = categoryId }, transaction, cancellationToken: ct));
            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = categoryId
                }, transaction, cancellationToken: ct));
            await transaction.CommitAsync(ct);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> ActivateCategory(int categoryId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.categorias
                SET activo = TRUE, fechaactualizacion = NOW()
                WHERE id = @Id AND activo = FALSE
                """;

            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = categoryId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> ExistsCategoryByName(string name, int? categoryId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT EXISTS (
                    SELECT 1 FROM public.categorias
                    WHERE LOWER(TRIM(nombre)) = LOWER(TRIM(@Nombre))
                      AND (CAST(@Id AS INTEGER) IS NULL OR id <> @Id)
                )
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<bool>(
                new CommandDefinition(sql, new
                {
                    Nombre = name,
                    Id = categoryId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> HasProviders(int categoryId, bool? active, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT EXISTS (
                    SELECT 1 FROM public.prestadores
                    WHERE categoriaid = @CategoriaId AND (CAST(@Activo AS BOOLEAN) IS NULL OR activo = @Activo)
                )
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<bool>(
                new CommandDefinition(sql, new
                {
                    CategoriaId = categoryId,
                    Activo = active
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
