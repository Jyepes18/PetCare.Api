using Dapper;
using Microsoft.Extensions.Logging;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class ProviderRepository : IProviderRepository
{
    private readonly ILogger<ProviderRepository> _logger;
    private readonly IPetCareClient _petCareClient;
    private readonly bool _publicOnly;

    public ProviderRepository(ILogger<ProviderRepository> logger, IPetCareClient petCareClient, bool publicOnly = true)
    {
        _logger = logger;
        _petCareClient = petCareClient;
        _publicOnly = publicOnly;
    }

    public async Task<int> InsertProvider(ProviderEntity providerEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                INSERT INTO public.prestadores
                    (usuarioid, categoriaid, nombrenegocio, telefono, direccion, descripcion, activo, fechacreacion, fechaactualizacion)
                SELECT @UsuarioId, @CategoriaId, @NombreNegocio, @Telefono, @Direccion, @Descripcion, @Activo, @FechaCreacion, @FechaActualizacion
                FROM public.usuarios u
                JOIN public.categorias c ON c.id = @CategoriaId
                WHERE u.id = @UsuarioId AND u.activo AND u.tipousuario = 2 AND c.activo
                FOR SHARE OF u, c
                RETURNING id
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<int>(
                new CommandDefinition(sql, new
                {
                    UsuarioId = providerEntity.UsuarioId,
                    CategoriaId = providerEntity.CategoriaId,
                    NombreNegocio = providerEntity.NombreNegocio,
                    Telefono = providerEntity.Telefono,
                    Direccion = providerEntity.Direccion,
                    Descripcion = providerEntity.Descripcion,
                    Activo = providerEntity.Activo,
                    FechaCreacion = providerEntity.FechaCreacion,
                    FechaActualizacion = providerEntity.FechaActualizacion
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<IEnumerable<ProviderEntity>> GetProviders(int? categoryId, string? businessName, bool? active, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT p.id, p.usuarioid, p.categoriaid, p.nombrenegocio, p.telefono, p.direccion,
                       p.descripcion, p.activo, p.fechacreacion, p.fechaactualizacion,
                       c.nombre AS NombreCategoria, u.nombre AS NombreUsuario
                FROM public.prestadores p
                INNER JOIN public.usuarios u ON u.id = p.usuarioid
                INNER JOIN public.categorias c ON c.id = p.categoriaid
                WHERE (CAST(@CategoriaId AS INTEGER) IS NULL OR p.categoriaid = @CategoriaId)
                  AND (CAST(@NombreNegocio AS TEXT) IS NULL OR p.nombrenegocio ILIKE '%' || @NombreNegocio || '%')
                  AND (CAST(@Activo AS BOOLEAN) IS NULL OR p.activo = @Activo)
                  AND (NOT @SoloPublicos OR (p.activo AND u.activo AND u.tipousuario = 2 AND c.activo))
                ORDER BY p.nombrenegocio ASC
                """;

            var result = await _petCareClient.Connection.QueryAsync<ProviderEntity>(
                new CommandDefinition(sql, new
                {
                    CategoriaId = categoryId,
                    NombreNegocio = businessName,
                    Activo = active,
                    SoloPublicos = _publicOnly
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ProviderEntity?> GetProvider(int providerId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT p.id, p.usuarioid, p.categoriaid, p.nombrenegocio, p.telefono, p.direccion,
                       p.descripcion, p.activo, p.fechacreacion, p.fechaactualizacion,
                       c.nombre AS NombreCategoria, u.nombre AS NombreUsuario
                FROM public.prestadores p
                INNER JOIN public.usuarios u ON u.id = p.usuarioid
                INNER JOIN public.categorias c ON c.id = p.categoriaid
                WHERE p.id = @Id
                  AND (NOT @SoloPublicos OR (p.activo AND u.activo AND u.tipousuario = 2 AND c.activo))
                """;

            var result = await _petCareClient.Connection.QuerySingleOrDefaultAsync<ProviderEntity>(
                new CommandDefinition(sql, new
                {
                    Id = providerId,
                    SoloPublicos = _publicOnly
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ProviderEntity?> GetProviderByUserId(int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT p.id, p.usuarioid, p.categoriaid, p.nombrenegocio, p.telefono, p.direccion,
                       p.descripcion, p.activo, p.fechacreacion, p.fechaactualizacion,
                       c.nombre AS NombreCategoria, u.nombre AS NombreUsuario
                FROM public.prestadores p
                INNER JOIN public.usuarios u ON u.id = p.usuarioid
                INNER JOIN public.categorias c ON c.id = p.categoriaid
                WHERE p.usuarioid = @UsuarioId
                """;

            var result = await _petCareClient.Connection.QuerySingleOrDefaultAsync<ProviderEntity>(
                new CommandDefinition(sql, new
                {
                    UsuarioId = userId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> UpdateProvider(ProviderEntity providerEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.prestadores
                SET categoriaid = @CategoriaId,
                    nombrenegocio = @NombreNegocio,
                    telefono = @Telefono,
                    direccion = @Direccion,
                    descripcion = @Descripcion,
                    fechaactualizacion = NOW()
                WHERE id = @Id AND usuarioid = @UsuarioId
                  AND EXISTS (SELECT 1 FROM public.categorias WHERE id = @CategoriaId AND activo FOR SHARE)
                """;

            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = providerEntity.Id,
                    UsuarioId = providerEntity.UsuarioId,
                    CategoriaId = providerEntity.CategoriaId,
                    NombreNegocio = providerEntity.NombreNegocio,
                    Telefono = providerEntity.Telefono,
                    Direccion = providerEntity.Direccion,
                    Descripcion = providerEntity.Descripcion
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> DeleteProvider(int providerId, int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                DELETE FROM public.prestadores
                WHERE id = @Id AND usuarioid = @UsuarioId
                """;

            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = providerId,
                    UsuarioId = userId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> DeactivateProvider(int providerId, int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.prestadores
                SET activo = FALSE, fechaactualizacion = NOW()
                WHERE id = @Id AND usuarioid = @UsuarioId AND activo = TRUE
                """;

            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = providerId,
                    UsuarioId = userId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> ActivateProvider(int providerId, int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.prestadores
                SET activo = TRUE, fechaactualizacion = NOW()
                WHERE id = @Id AND usuarioid = @UsuarioId AND activo = FALSE
                  AND EXISTS (SELECT 1 FROM public.usuarios WHERE id = @UsuarioId AND activo AND tipousuario = 2 FOR SHARE)
                  AND EXISTS (SELECT 1 FROM public.categorias WHERE id = prestadores.categoriaid AND activo FOR SHARE)
                """;

            var result = await _petCareClient.Connection.ExecuteAsync(
                new CommandDefinition(sql, new
                {
                    Id = providerId,
                    UsuarioId = userId
                }, cancellationToken: ct));
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> HasServices(int providerId, CancellationToken ct)
    {
        try
        {
            // Until the relationship is defined, block the operation if the table appears.
            const string sql = """
                SELECT EXISTS (
                    SELECT 1 FROM pg_catalog.pg_class
                    WHERE oid = TO_REGCLASS('public.servicios')
                )
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<bool>(
                new CommandDefinition(sql, cancellationToken: ct));
            if (result)
                throw new System.Data.ConstraintException("Unverified provider relationship: public.servicios");

            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> HasReservations(int providerId, CancellationToken ct)
    {
        try
        {
            // Until the relationship is defined, block the operation if the table appears.
            const string sql = """
                SELECT EXISTS (
                    SELECT 1 FROM pg_catalog.pg_class
                    WHERE oid = TO_REGCLASS('public.reservas')
                )
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<bool>(
                new CommandDefinition(sql, cancellationToken: ct));
            if (result)
                throw new System.Data.ConstraintException("Unverified provider relationship: public.reservas");

            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> HasAvailabilities(int providerId, CancellationToken ct)
    {
        try
        {
            // Until the relationship is defined, block the operation if the table appears.
            const string sql = """
                SELECT EXISTS (
                    SELECT 1 FROM pg_catalog.pg_class
                    WHERE oid = TO_REGCLASS('public.disponibilidades')
                )
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<bool>(
                new CommandDefinition(sql, cancellationToken: ct));
            if (result)
                throw new System.Data.ConstraintException("Unverified provider relationship: public.disponibilidades");

            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> HasActiveReservations(int providerId, CancellationToken ct)
    {
        try
        {
            // Until the relationship is defined, block the operation if the table appears.
            const string sql = """
                SELECT EXISTS (
                    SELECT 1 FROM pg_catalog.pg_class
                    WHERE oid = TO_REGCLASS('public.reservas')
                )
                """;

            var result = await _petCareClient.Connection.ExecuteScalarAsync<bool>(
                new CommandDefinition(sql, cancellationToken: ct));
            if (result)
                throw new System.Data.ConstraintException("Unverified provider relationship: public.reservas");

            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
