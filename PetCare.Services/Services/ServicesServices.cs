using Microsoft.Extensions.Logging;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class ServicesServices : IServicesServices
{
    private readonly IProviderRepository _providerRepository;
    private readonly ILogger<ServicesServices> _logger;
    private readonly IServiceRespository _serviceRespository;

    public ServicesServices(
        ILogger<ServicesServices> logger,
        IServiceRespository serviceRespository, IProviderRepository providerRepository)
    {
        _logger = logger;
        _providerRepository = providerRepository;
        _serviceRespository = serviceRespository;
    }

    public async Task<Result<string, int>> InsertService(
        int userId, Service service, CancellationToken ct)
    {
        try
        {
            var provider = await _providerRepository.GetProviderByUserId(userId, ct);
            if (provider is null)
                return Result<string, int>.Failure("Prestador no encontrado", 404);

            ServiceEntity entity = new ServiceEntity()
            {
                PrestadorId = provider.Id,
                Nombre = service.Nombre,
                Descripcion = service.Descripcion,
                Precio = service.Precio,
                DuracionMinutos = service.DuracionMinutos,
                Activo = service.Activo,
                FechaCreacion = service.FechaCreacion,
                FechaActualizacion = service.FechaActualizacion
            };

            int affectedRows = await _serviceRespository
                .InsertService(entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Servicio registrado correctamente", 201)
                : Result<string, int>.Failure("No se pudo registrar el servicio", 400);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogWarning(e, "Provider not found");

            return Result<string, int>.Failure(
                "El prestador asociado no existe", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertService");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ServiceResponse>, int>> GetServices(
        CancellationToken ct)
    {
        try
        {
            IEnumerable<ServiceEntity> entities = await _serviceRespository
                .GetServices(ct);

            List<ServiceResponse> services = entities.Select(entity => new ServiceResponse
            {
                Id = entity.Id,
                PrestadorId = entity.PrestadorId,
                Nombre = entity.Nombre,
                Descripcion = entity.Descripcion,
                Precio = entity.Precio,
                DuracionMinutos = entity.DuracionMinutos,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion
            }).ToList();

            return Result<IEnumerable<ServiceResponse>, int>.Success(services, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetServices");
            throw;
        }
    }

    public async Task<Result<ServiceResponse, int>> GetServiceById(
        int id, CancellationToken ct)
    {
        try
        {
            ServiceEntity? entity = await _serviceRespository
                .GetServiceById(id, ct);

            return entity is null
                ? Result<ServiceResponse, int>.Failure("Servicio no encontrado", 404)
                : Result<ServiceResponse, int>.Success(new ServiceResponse
                {
                    Id = entity.Id,
                    PrestadorId = entity.PrestadorId,
                    Nombre = entity.Nombre,
                    Descripcion = entity.Descripcion,
                    Precio = entity.Precio,
                    DuracionMinutos = entity.DuracionMinutos,
                    Activo = entity.Activo,
                    FechaCreacion = entity.FechaCreacion,
                    FechaActualizacion = entity.FechaActualizacion
                }, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetServiceById");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ServiceResponse>, int>> GetServicesByProviderId(
        int providerId, CancellationToken ct)
    {
        try
        {
            IEnumerable<ServiceEntity> entities = await _serviceRespository
                .GetServicesByProviderId(providerId, ct);

            List<ServiceResponse> services = entities.Select(entity => new ServiceResponse
            {
                Id = entity.Id,
                PrestadorId = entity.PrestadorId,
                Nombre = entity.Nombre,
                Descripcion = entity.Descripcion,
                Precio = entity.Precio,
                DuracionMinutos = entity.DuracionMinutos,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion
            }).ToList();

            return Result<IEnumerable<ServiceResponse>, int>.Success(services, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetServicesByProviderId");
            throw;
        }
    }

    public async Task<Result<string, int>> UpdateService(
        int userId, int id, UpdateServiceRequest service, CancellationToken ct)
    {
        try
        {
            ServiceEntity entity = new ServiceEntity()
            {
                Id = id,
                Nombre = service.Nombre,
                Descripcion = service.Descripcion,
                Precio = service.Precio,
                DuracionMinutos = service.DuracionMinutos
            };

            int affectedRows = await _serviceRespository
                .UpdateService(userId, entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Servicio actualizado correctamente", 200)
                : Result<string, int>.Failure("Servicio no encontrado", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateService");
            throw;
        }
    }

    public async Task<Result<string, int>> DeleteService(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _serviceRespository
                .DeleteService(userId, id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Servicio eliminado correctamente", 200)
                : Result<string, int>.Failure("Servicio no encontrado", 404);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogWarning(e, "Service deletion blocked by a foreign key");

            return Result<string, int>.Failure(
                "El servicio tiene registros asociados", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteService");
            throw;
        }
    }

    public async Task<Result<string, int>> ActivateService(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _serviceRespository
                .ActivateService(userId, id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Servicio activado correctamente", 200)
                : Result<string, int>.Failure("Servicio no encontrado", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateService");
            throw;
        }
    }

    public async Task<Result<string, int>> DeactivateService(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _serviceRespository
                .DeactivateService(userId, id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Servicio desactivado correctamente", 200)
                : Result<string, int>.Failure("Servicio no encontrado", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateService");
            throw;
        }
    }
}