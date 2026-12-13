using Dapper;
using Microsoft.Extensions.Logging;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class ServiceRespository : IServiceRespository
{
    private readonly ILogger<ServiceRespository> _logger;
    private readonly IPetCareClient _petCareClient;

    public ServiceRespository(ILogger<ServiceRespository> logger, IPetCareClient petCareClient)
    {
        _logger = logger;
        _petCareClient = petCareClient;
    }


    public async Task<int> InsertService(ServiceEntity serviceEntity, CancellationToken ct)
    {
        try
        {
            string sql = """
                         INSERT INTO public.servicios
                         (
                             prestadorid,
                             nombre,
                             descripcion,
                             precio,
                             duracionminutos
                         )
                         VALUES
                         (
                             @PrestadorId,
                             @Nombre,
                             @Descripcion,
                             @Precio,
                             @DuracionMinutos
                         )
                         """;

            var result = await _petCareClient.Connection.ExecuteAsync(sql,new
            {
                PrestadorId = serviceEntity.PrestadorId,
                Nombre = serviceEntity.Nombre,
                Descripcion = serviceEntity.Descripcion,
                Precio = serviceEntity.Precio,
                DuracionMinutos = serviceEntity.DuracionMinutos,
            });

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError("Error inserting service", e);
            throw;
        }
    }

    public async Task<int> UpdateService(int userId, ServiceEntity serviceEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                               UPDATE public.servicios
                               SET nombre = @Nombre,
                                   descripcion = @Descripcion,
                                   precio = @Precio,
                                   duracionminutos = @DuracionMinutos,
                                   fechaactualizacion = NOW()
                               WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                               """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                UserId = userId, Id = serviceEntity.Id,
                Nombre = serviceEntity.Nombre,
                Descripcion = serviceEntity.Descripcion,
                Precio = serviceEntity.Precio,
                DuracionMinutos = serviceEntity.DuracionMinutos
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error updating service");
            throw;
        }
    }

    public async Task<ServiceEntity?> GetServiceById(int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                               SELECT id,
                                      prestadorid,
                                      nombre,
                                      descripcion,
                                      precio,
                                      duracionminutos,
                                      activo,
                                      fechacreacion,
                                      fechaactualizacion
                               FROM public.servicios
                               WHERE id = @Id
                               """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QuerySingleOrDefaultAsync<ServiceEntity>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error getting service by id");
            throw;
        }
    }

    public async Task<IEnumerable<ServiceEntity>> GetServices(CancellationToken ct)
    {
        try
        {
            const string sql = """
                               SELECT id,
                                      prestadorid,
                                      nombre,
                                      descripcion,
                                      precio,
                                      duracionminutos,
                                      activo,
                                      fechacreacion,
                                      fechaactualizacion
                               FROM public.servicios
                               ORDER BY id DESC
                               """;

            CommandDefinition command = new CommandDefinition(
                sql, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QueryAsync<ServiceEntity>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error getting services");
            throw;
        }
    }

    public async Task<int> DeleteService(int userId, int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                               DELETE FROM public.servicios
                               WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                               """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                UserId = userId, Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error deleting service");
            throw;
        }
    }

    public async Task<int> ActivateService(int userId, int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                               UPDATE public.servicios
                               SET activo = TRUE,
                                   fechaactualizacion = NOW()
                               WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                               """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                UserId = userId, Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error activating service");
            throw;
        }
    }

    public async Task<int> DeactivateService(int userId, int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                               UPDATE public.servicios
                               SET activo = FALSE,
                                   fechaactualizacion = NOW()
                               WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                               """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                UserId = userId, Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error deactivating service");
            throw;
        }
    }

    public async Task<IEnumerable<ServiceEntity>> GetServicesByProviderId(
        int providerId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                               SELECT id,
                                      prestadorid,
                                      nombre,
                                      descripcion,
                                      precio,
                                      duracionminutos,
                                      activo,
                                      fechacreacion,
                                      fechaactualizacion
                               FROM public.servicios
                               WHERE prestadorid = @PrestadorId
                               ORDER BY id DESC
                               """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = providerId
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QueryAsync<ServiceEntity>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error getting services by provider id");
            throw;
        }
    }
}