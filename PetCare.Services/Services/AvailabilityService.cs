using Microsoft.Extensions.Logging;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class AvailabilityService : IAvailabilityService
{
    private readonly IProviderRepository _providerRepository;
    private readonly ILogger<AvailabilityService> _logger;
    private readonly IAvailabilityRepository _availabilityRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly IServiceRespository _serviceRespository;

    public AvailabilityService(
        ILogger<AvailabilityService> logger,
        IAvailabilityRepository availabilityRepository,
        IReservationRepository reservationRepository,
        IServiceRespository serviceRespository, IProviderRepository providerRepository)
    {
        _logger = logger;
        _providerRepository = providerRepository;
        _availabilityRepository = availabilityRepository;
        _reservationRepository = reservationRepository;
        _serviceRespository = serviceRespository;
    }

    public async Task<Result<string, int>> InsertAvailability(
        int userId, Availability availability, CancellationToken ct)
    {
        try
        {
            var provider = await _providerRepository.GetProviderByUserId(userId, ct);
            if (provider is null)
                return Result<string, int>.Failure("Prestador no encontrado", 404);

            if (!IsValidSchedule(
                    (int)availability.DiaSemana,
                    availability.HoraInicio,
                    availability.HoraFin))
            {
                return Result<string, int>.Failure(
                    "Los datos del horario no son válidos", 400);
            }

            AvailabilityEntity entity = new AvailabilityEntity
            {
                PrestadorId = provider.Id,
                DiaSemana = (int)availability.DiaSemana,
                HoraInicio = availability.HoraInicio,
                HoraFin = availability.HoraFin
            };

            int affectedRows = await _availabilityRepository
                .InsertAvailability(entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Disponibilidad registrada correctamente", 201)
                : Result<string, int>.Failure(
                    "No se pudo registrar la disponibilidad", 400);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Result<string, int>.Failure(
                "El prestador no existe", 404);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Result<string, int>.Failure(
                "El horario se cruza con otra disponibilidad", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertAvailability");
            throw;
        }
    }

    public async Task<Result<IEnumerable<AvailabilityResponse>, int>>
        GetAvailabilities(CancellationToken ct)
    {
        try
        {
            var entities = await _availabilityRepository
                .GetAvailabilities(ct);

            var result = entities.Select(MapAvailability).ToList();

            return Result<IEnumerable<AvailabilityResponse>, int>
                .Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilities");
            throw;
        }
    }

    public async Task<Result<AvailabilityResponse, int>>
        GetAvailabilityById(int id, CancellationToken ct)
    {
        try
        {
            var entity = await _availabilityRepository
                .GetAvailabilityById(id, ct);

            return entity is null
                ? Result<AvailabilityResponse, int>.Failure(
                    "Disponibilidad no encontrada", 404)
                : Result<AvailabilityResponse, int>.Success(
                    MapAvailability(entity), 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilityById");
            throw;
        }
    }

    public async Task<Result<IEnumerable<AvailabilityResponse>, int>>
        GetAvailabilitiesByProviderId(
            int providerId, CancellationToken ct)
    {
        try
        {
            var entities = await _availabilityRepository
                .GetAvailabilitiesByProviderId(providerId, ct);

            var result = entities.Select(MapAvailability).ToList();

            return Result<IEnumerable<AvailabilityResponse>, int>
                .Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilitiesByProviderId");
            throw;
        }
    }

    public async Task<Result<string, int>> UpdateAvailability(
        int userId, int id, UpdateAvailabilityRequest availability, CancellationToken ct)
    {
        try
        {
            if (!IsValidSchedule(
                (int)availability.DiaSemana,
                availability.HoraInicio,
                availability.HoraFin))
            {
                return Result<string, int>.Failure(
                    "El horario no es válido", 400);
            }

            AvailabilityEntity entity = new AvailabilityEntity
            {
                Id = id,
                DiaSemana = (int)availability.DiaSemana,
                HoraInicio = availability.HoraInicio,
                HoraFin = availability.HoraFin
            };

            int affectedRows = await _availabilityRepository
                .UpdateAvailability(userId, entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Disponibilidad actualizada correctamente", 200)
                : Result<string, int>.Failure(
                    "Disponibilidad no encontrada", 404);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Result<string, int>.Failure(
                "El horario se cruza con otra disponibilidad", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateAvailability");
            throw;
        }
    }

    public async Task<Result<string, int>> DeleteAvailability(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _availabilityRepository
                .DeleteAvailability(userId, id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Disponibilidad eliminada correctamente", 200)
                : Result<string, int>.Failure(
                    "Disponibilidad no encontrada", 404);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Result<string, int>.Failure(
                "La disponibilidad tiene registros asociados", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteAvailability");
            throw;
        }
    }

    public async Task<Result<string, int>> ActivateAvailability(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _availabilityRepository
                .ActivateAvailability(userId, id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Disponibilidad activada correctamente", 200)
                : Result<string, int>.Failure(
                    "Disponibilidad no encontrada", 404);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Result<string, int>.Failure(
                "El horario se cruza con otra disponibilidad", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateAvailability");
            throw;
        }
    }

    public async Task<Result<string, int>> DeactivateAvailability(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _availabilityRepository
                .DeactivateAvailability(userId, id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Disponibilidad desactivada correctamente", 200)
                : Result<string, int>.Failure(
                    "Disponibilidad no encontrada", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateAvailability");
            throw;
        }
    }

    public async Task<Result<IEnumerable<AvailableSlotResponse>, int>>
        GetAvailableSlots(
            int providerId,
            int serviceId,
            DateTime fecha,
            CancellationToken ct)
    {
        try
        {
            TimeZoneInfo timeZone =
                TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

            DateTime now = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow, timeZone);

            if (fecha.Date < now.Date)
            {
                return Result<IEnumerable<AvailableSlotResponse>, int>
                    .Failure("La fecha no puede ser anterior a hoy", 400);
            }

            ServiceEntity? service = await _serviceRespository
                .GetServiceById(serviceId, ct);

            if (service is null)
            {
                return Result<IEnumerable<AvailableSlotResponse>, int>
                    .Failure("Servicio no encontrado", 404);
            }

            if (!service.Activo ||
                service.PrestadorId != providerId ||
                service.DuracionMinutos <= 0)
            {
                return Result<IEnumerable<AvailableSlotResponse>, int>
                    .Failure("El servicio no está disponible", 400);
            }

            var availabilities = await _availabilityRepository
                .GetAvailabilitiesByProviderId(providerId, ct);

            var schedules = availabilities
                .Where(x => x.Activo &&
                    x.DiaSemana == (int)fecha.DayOfWeek)
                .OrderBy(x => x.HoraInicio)
                .ToList();

            var reservations = await _reservationRepository
                .GetReservationsByProviderId(providerId, ct);

            var occupied = reservations
                .Where(x => x.Fecha.Date == fecha.Date &&
                    (x.Estado == (int)ReservationStatus.Pendiente ||
                     x.Estado == (int)ReservationStatus.Confirmada))
                .ToList();

            List<AvailableSlotResponse> slots = new();

            TimeSpan duration = TimeSpan.FromMinutes(
                service.DuracionMinutos);

            TimeSpan interval = TimeSpan.FromMinutes(15);

            foreach (var schedule in schedules)
            {
                for (TimeSpan start = schedule.HoraInicio;
                     start + duration <= schedule.HoraFin;
                     start += interval)
                {
                    ct.ThrowIfCancellationRequested();

                    TimeSpan end = start + duration;

                    if (end >= TimeSpan.FromDays(1))
                        continue;

                    if (fecha.Date.Add(start) <= now)
                        continue;

                    bool overlap = occupied.Any(x =>
                        x.HoraInicio < end &&
                        x.HoraFin > start);

                    if (!overlap)
                    {
                        slots.Add(new AvailableSlotResponse
                        {
                            HoraInicio = start,
                            HoraFin = end
                        });
                    }
                }
            }

            return Result<IEnumerable<AvailableSlotResponse>, int>
                .Success(slots, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailableSlots");
            throw;
        }
    }

    private static bool IsValidSchedule(
        int dayOfWeek,
        TimeSpan horaInicio,
        TimeSpan horaFin)
    {
        return dayOfWeek >= 0 &&
               dayOfWeek <= 6 &&
               horaInicio >= TimeSpan.Zero &&
               horaFin < TimeSpan.FromDays(1) &&
               horaFin > horaInicio;
    }

    private static AvailabilityResponse MapAvailability(
        AvailabilityEntity entity)
    {
        return new AvailabilityResponse
        {
            Id = entity.Id,
            PrestadorId = entity.PrestadorId,
            DiaSemana = (DiaSemana)entity.DiaSemana,
            HoraInicio = entity.HoraInicio,
            HoraFin = entity.HoraFin,
            Activo = entity.Activo,
            FechaCreacion = entity.FechaCreacion,
            FechaActualizacion = entity.FechaActualizacion
        };
    }
}