using Microsoft.Extensions.Logging;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class ReservationService : IReservationService
{
    private readonly ILogger<ReservationService> _logger;
    private readonly IReservationRepository _reservationRepository;
    private readonly IServiceRespository _serviceRespository;
    private readonly IAvailabilityRepository _availabilityRepository;

    public ReservationService(ILogger<ReservationService> logger, IReservationRepository reservationRepository,
        IServiceRespository serviceRespository, IAvailabilityRepository availabilityRepository)
    {
        _logger = logger;
        _reservationRepository = reservationRepository;
        _serviceRespository = serviceRespository;
        _availabilityRepository = availabilityRepository;
    }
    public async Task<Result<string, int>> InsertReservation(
        Reservation reservation, CancellationToken ct)
    {
        try
        {
            if (reservation.HoraInicio < TimeSpan.Zero ||
                reservation.HoraInicio >= TimeSpan.FromDays(1))
            {
                return Result<string, int>.Failure(
                    "La hora de inicio no es válida", 400);
            }

            TimeZoneInfo timeZone =
                TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

            DateTime fechaActual = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow, timeZone);

            DateTime fechaReserva = reservation.Fecha.Date
                .Add(reservation.HoraInicio);

            if (fechaReserva <= fechaActual)
            {
                return Result<string, int>.Failure(
                    "No se pueden registrar reservas en fechas u horas anteriores",
                    400);
            }

            ServiceEntity? service = await _serviceRespository
                .GetServiceById(reservation.ServicioId, ct);

            if (service is null)
            {
                return Result<string, int>.Failure(
                    "Servicio no encontrado", 404);
            }

            if (!service.Activo)
            {
                return Result<string, int>.Failure(
                    "El servicio no se encuentra activo", 400);
            }

            if (service.PrestadorId != reservation.PrestadorId)
            {
                return Result<string, int>.Failure(
                    "El servicio no pertenece al prestador seleccionado", 400);
            }

            TimeSpan horaFin = reservation.HoraInicio.Add(
                TimeSpan.FromMinutes(service.DuracionMinutos));

            if (horaFin >= TimeSpan.FromDays(1))
            {
                return Result<string, int>.Failure(
                    "La reserva debe finalizar el mismo día", 400);
            }

            bool availability = await _availabilityRepository.ExistsAvailability(
                reservation.PrestadorId,
                (int)reservation.Fecha.DayOfWeek,
                reservation.HoraInicio,
                horaFin,
                ct);

            if (!availability)
            {
                return Result<string, int>.Failure(
                    "El prestador no tiene disponibilidad en el horario seleccionado",
                    409);
            }

            bool existsReservation = await _reservationRepository
                .ExistsReservationOverlap(
                    reservation.PrestadorId,
                    reservation.Fecha,
                    reservation.HoraInicio,
                    horaFin,
                    ct);

            if (existsReservation)
            {
                return Result<string, int>.Failure(
                    "El horario seleccionado no está disponible", 409);
            }

            ReservationEntity entity = new ReservationEntity()
            {
                ClienteId = reservation.ClienteId,
                MascotaId = reservation.MascotaId,
                PrestadorId = reservation.PrestadorId,
                ServicioId = reservation.ServicioId,
                Fecha = reservation.Fecha.Date,
                HoraInicio = reservation.HoraInicio,
                HoraFin = horaFin,
                Precio = service.Precio,
                Estado = (int)ReservationStatus.Pendiente,
                Observaciones = reservation.Observaciones
            };

            int affectedRows = await _reservationRepository
                .InsertReservation(entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Reserva registrada correctamente", 201)
                : Result<string, int>.Failure(
                    "No se pudo registrar la reserva", 400);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogWarning(e, "Invalid reservation relationships");

            string message = e.ConstraintName switch
            {
                "fk_reservas_usuarios" =>
                    "El cliente no existe",

                "fk_reservas_mascotas" =>
                    "La mascota no existe o no pertenece al cliente",

                "fk_reservas_prestadores" =>
                    "El prestador no existe",

                "fk_reservas_servicios" =>
                    "El servicio no pertenece al prestador seleccionado",

                _ => "La reserva contiene registros asociados inválidos"
            };

            return Result<string, int>.Failure(message, 400);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            _logger.LogWarning(e, "Reservation schedule conflict");

            return Result<string, int>.Failure(
                "El horario seleccionado ya se encuentra reservado", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertReservation");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ReservationResponse>, int>> GetReservations(
        int userId, TipoUsuario userType, CancellationToken ct)
    {
        try
        {
            IEnumerable<ReservationEntity> entities =
                await _reservationRepository.GetReservations(userId, userType == TipoUsuario.Prestador, ct);

            List<ReservationResponse> reservations =
                entities.Select(MapReservation).ToList();

            return Result<IEnumerable<ReservationResponse>, int>
                .Success(reservations, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservations");
            throw;
        }
    }

    public async Task<Result<ReservationResponse, int>> GetReservationById(
        int id, int userId, TipoUsuario userType, CancellationToken ct)
    {
        try
        {
            ReservationEntity? entity = await _reservationRepository
                .GetOwnedReservation(id, userId, userType == TipoUsuario.Prestador, ct);

            return entity is null
                ? Result<ReservationResponse, int>.Failure(
                    "Reserva no encontrada", 404)
                : Result<ReservationResponse, int>.Success(
                    MapReservation(entity), 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationById");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ReservationResponse>, int>>
        GetReservationsByClientId(int clientId, CancellationToken ct)
    {
        try
        {
            IEnumerable<ReservationEntity> entities =
                await _reservationRepository
                    .GetReservationsByClientId(clientId, ct);

            List<ReservationResponse> reservations =
                entities.Select(MapReservation).ToList();

            return Result<IEnumerable<ReservationResponse>, int>
                .Success(reservations, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationsByClientId");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ReservationResponse>, int>>
        GetReservationsByProviderId(int providerId, CancellationToken ct)
    {
        try
        {
            IEnumerable<ReservationEntity> entities =
                await _reservationRepository
                    .GetReservationsByProviderId(providerId, ct);

            List<ReservationResponse> reservations =
                entities.Select(MapReservation).ToList();

            return Result<IEnumerable<ReservationResponse>, int>
                .Success(reservations, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationsByProviderId");
            throw;
        }
    }

    public async Task<Result<string, int>> ConfirmReservation(
        int id, int userId, TipoUsuario userType, CancellationToken ct)
    {
        try
        {
            ReservationEntity? entity = await _reservationRepository
                .GetOwnedReservation(id, userId, userType == TipoUsuario.Prestador, ct);

            if (entity is null)
            {
                return Result<string, int>.Failure(
                    "Reserva no encontrada", 404);
            }

            if (entity.Estado != (int)ReservationStatus.Pendiente)
            {
                return Result<string, int>.Failure(
                    "Solo se pueden confirmar reservas pendientes", 409);
            }

            int affectedRows = await _reservationRepository
                .ConfirmReservation(id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Reserva confirmada correctamente", 200)
                : Result<string, int>.Failure(
                    "No se pudo confirmar la reserva", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ConfirmReservation");
            throw;
        }
    }

    public async Task<Result<string, int>> CancelReservation(
        int id, int userId, TipoUsuario userType,
        CancelReservationRequest reservation,
        CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(reservation.MotivoCancelacion))
            {
                return Result<string, int>.Failure(
                    "El motivo de cancelación es obligatorio", 400);
            }

            ReservationEntity? entity = await _reservationRepository
                .GetOwnedReservation(id, userId, userType == TipoUsuario.Prestador, ct);

            if (entity is null)
            {
                return Result<string, int>.Failure(
                    "Reserva no encontrada", 404);
            }

            if (entity.Estado != (int)ReservationStatus.Pendiente &&
                entity.Estado != (int)ReservationStatus.Confirmada)
            {
                return Result<string, int>.Failure(
                    "La reserva no se puede cancelar en su estado actual", 409);
            }

            int affectedRows = await _reservationRepository
                .CancelReservation(
                    id, reservation.MotivoCancelacion.Trim(), ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Reserva cancelada correctamente", 200)
                : Result<string, int>.Failure(
                    "No se pudo cancelar la reserva", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in CancelReservation");
            throw;
        }
    }

    public async Task<Result<string, int>> CompleteReservation(
        int id, int userId, TipoUsuario userType, CancellationToken ct)
    {
        try
        {
            ReservationEntity? entity = await _reservationRepository
                .GetOwnedReservation(id, userId, userType == TipoUsuario.Prestador, ct);

            if (entity is null)
            {
                return Result<string, int>.Failure(
                    "Reserva no encontrada", 404);
            }

            if (entity.Estado != (int)ReservationStatus.Confirmada)
            {
                return Result<string, int>.Failure(
                    "Solo se pueden completar reservas confirmadas", 409);
            }

            int affectedRows = await _reservationRepository
                .CompleteReservation(id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Reserva completada correctamente", 200)
                : Result<string, int>.Failure(
                    "La reserva aún no ha finalizado o cambió de estado", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in CompleteReservation");
            throw;
        }
    }

    public async Task<Result<string, int>> RejectReservation(
        int id, int userId, TipoUsuario userType, CancellationToken ct)
    {
        try
        {
            ReservationEntity? entity = await _reservationRepository
                .GetOwnedReservation(id, userId, userType == TipoUsuario.Prestador, ct);

            if (entity is null)
            {
                return Result<string, int>.Failure(
                    "Reserva no encontrada", 404);
            }

            if (entity.Estado != (int)ReservationStatus.Pendiente)
            {
                return Result<string, int>.Failure(
                    "Solo se pueden rechazar reservas pendientes", 409);
            }

            int affectedRows = await _reservationRepository
                .RejectReservation(id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Reserva rechazada correctamente", 200)
                : Result<string, int>.Failure(
                    "No se pudo rechazar la reserva", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in RejectReservation");
            throw;
        }
    }

    private static ReservationResponse MapReservation(
        ReservationEntity entity)
    {
        return new ReservationResponse
        {
            Id = entity.Id,
            ClienteId = entity.ClienteId,
            MascotaId = entity.MascotaId,
            PrestadorId = entity.PrestadorId,
            ServicioId = entity.ServicioId,
            Fecha = entity.Fecha,
            HoraInicio = entity.HoraInicio,
            HoraFin = entity.HoraFin,
            Precio = entity.Precio,
            Estado = (ReservationStatus)entity.Estado,
            Observaciones = entity.Observaciones,
            MotivoCancelacion = entity.MotivoCancelacion,
            FechaCreacion = entity.FechaCreacion,
            FechaActualizacion = entity.FechaActualizacion
        };
    }
}