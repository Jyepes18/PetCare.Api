using Dapper;
using Microsoft.Extensions.Logging;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ILogger<ReservationRepository> _logger;
    private readonly IPetCareClient _petCareClient;

    public ReservationRepository(
        ILogger<ReservationRepository> logger,
        IPetCareClient petCareClient)
    {
        _logger = logger;
        _petCareClient = petCareClient;
    }

    public async Task<int> InsertReservation(
        ReservationEntity reservationEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                INSERT INTO public.reservas
                (
                    clienteid,
                    mascotaid,
                    prestadorid,
                    servicioid,
                    fecha,
                    horainicio,
                    horafin,
                    precio,
                    estado,
                    observaciones
                )
                SELECT
                    @ClienteId,
                    @MascotaId,
                    @PrestadorId,
                    @ServicioId,
                    @Fecha,
                    @HoraInicio,
                    @HoraFin,
                    @Precio,
                    @Estado,
                    @Observaciones
                WHERE EXISTS (SELECT 1 FROM public.mascotas WHERE id = @MascotaId AND usuarioid = @ClienteId)
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                ClienteId = reservationEntity.ClienteId,
                MascotaId = reservationEntity.MascotaId,
                PrestadorId = reservationEntity.PrestadorId,
                ServicioId = reservationEntity.ServicioId,
                Fecha = reservationEntity.Fecha.Date,
                HoraInicio = reservationEntity.HoraInicio,
                HoraFin = reservationEntity.HoraFin,
                Precio = reservationEntity.Precio,
                Estado = reservationEntity.Estado,
                Observaciones = reservationEntity.Observaciones
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error inserting reservation");
            throw;
        }
    }

    public async Task<IEnumerable<ReservationEntity>> GetReservations(
        int userId, bool isProvider, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.reservas
                WHERE ((NOT @IsProvider AND clienteid = @UserId) OR
                       (@IsProvider AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)))
                ORDER BY id DESC
                """;

            CommandDefinition command = new CommandDefinition(
                sql, new { UserId = userId, IsProvider = isProvider }, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QueryAsync<ReservationEntity>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservations");
            throw;
        }
    }

    public Task<ReservationEntity?> GetOwnedReservation(int id, int userId, bool isProvider, CancellationToken ct)
    {
        const string sql = """
            SELECT * FROM public.reservas
            WHERE id = @Id AND ((NOT @IsProvider AND clienteid = @UserId) OR
                       (@IsProvider AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)))
            """;
        var command = new CommandDefinition(sql, new { Id = id, UserId = userId, IsProvider = isProvider }, cancellationToken: ct);
        return _petCareClient.Connection.QuerySingleOrDefaultAsync<ReservationEntity>(command);
    }

    public async Task<ReservationEntity?> GetReservationById(
        int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.reservas
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QuerySingleOrDefaultAsync<ReservationEntity>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationById");
            throw;
        }
    }

    public async Task<IEnumerable<ReservationEntity>> GetReservationsByClientId(
        int clientId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.reservas
                WHERE clienteid = @ClienteId
                ORDER BY fecha DESC, horainicio DESC
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                ClienteId = clientId
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QueryAsync<ReservationEntity>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationsByClientId");
            throw;
        }
    }

    public async Task<IEnumerable<ReservationEntity>> GetReservationsByProviderId(
        int providerId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.reservas
                WHERE prestadorid = @PrestadorId
                ORDER BY fecha DESC, horainicio DESC
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = providerId
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QueryAsync<ReservationEntity>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationsByProviderId");
            throw;
        }
    }

    public async Task<bool> ExistsReservationOverlap(
        int providerId,
        DateTime fecha,
        TimeSpan horaInicio,
        TimeSpan horaFin,
        CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT EXISTS
                (
                    SELECT 1
                    FROM public.reservas
                    WHERE prestadorid = @PrestadorId
                    AND fecha = @Fecha
                    AND estado IN (1, 2)
                    AND horainicio < @HoraFin
                    AND horafin > @HoraInicio
                )
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = providerId,
                Fecha = fecha.Date,
                HoraInicio = horaInicio,
                HoraFin = horaFin
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection
                .QuerySingleAsync<bool>(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ExistsReservationOverlap");
            throw;
        }
    }

    public async Task<int> ConfirmReservation(
        int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.reservas
                SET estado = 2,
                    fechaactualizacion = NOW()
                WHERE id = @Id
                AND estado = 1
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ConfirmReservation");
            throw;
        }
    }

    public async Task<int> CancelReservation(
        int id, string motivoCancelacion, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.reservas
                SET estado = 3,
                    motivocancelacion = @MotivoCancelacion,
                    fechaactualizacion = NOW()
                WHERE id = @Id
                AND estado IN (1, 2)
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id,
                MotivoCancelacion = motivoCancelacion
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in CancelReservation");
            throw;
        }
    }

    public async Task<int> CompleteReservation(
        int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.reservas
                SET estado = 4,
                    fechaactualizacion = NOW()
                WHERE id = @Id
                AND estado = 2
                AND fecha + horafin <=
                    (NOW() AT TIME ZONE 'America/Bogota')
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in CompleteReservation");
            throw;
        }
    }

    public async Task<int> RejectReservation(
        int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.reservas
                SET estado = 5,
                    fechaactualizacion = NOW()
                WHERE id = @Id
                AND estado = 1
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id
            }, cancellationToken: ct);

            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in RejectReservation");
            throw;
        }
    }
}