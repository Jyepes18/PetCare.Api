using Dapper;
using Microsoft.Extensions.Logging;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class AvailabilityRepository : IAvailabilityRepository
{
    private readonly ILogger<AvailabilityRepository> _logger;
    private readonly IPetCareClient _petCareClient;

    public AvailabilityRepository(
        ILogger<AvailabilityRepository> logger,
        IPetCareClient petCareClient)
    {
        _logger = logger;
        _petCareClient = petCareClient;
    }

    public async Task<int> InsertAvailability(
        AvailabilityEntity entity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                INSERT INTO public.disponibilidades
                (
                    prestadorid,
                    diasemana,
                    horainicio,
                    horafin
                )
                VALUES
                (
                    @PrestadorId,
                    @DiaSemana,
                    @HoraInicio,
                    @HoraFin
                )
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = entity.PrestadorId,
                DiaSemana = entity.DiaSemana,
                HoraInicio = entity.HoraInicio,
                HoraFin = entity.HoraFin
            }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertAvailability");
            throw;
        }
    }

    public async Task<IEnumerable<AvailabilityEntity>> GetAvailabilities(
        CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.disponibilidades
                ORDER BY prestadorid, diasemana, horainicio
                """;

            CommandDefinition command = new CommandDefinition(
                sql, cancellationToken: ct);

            return await _petCareClient.Connection
                .QueryAsync<AvailabilityEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilities");
            throw;
        }
    }

    public async Task<AvailabilityEntity?> GetAvailabilityById(
        int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.disponibilidades
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(
                sql, new { Id = id }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QuerySingleOrDefaultAsync<AvailabilityEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilityById");
            throw;
        }
    }

    public async Task<IEnumerable<AvailabilityEntity>>
        GetAvailabilitiesByProviderId(
            int providerId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.disponibilidades
                WHERE prestadorid = @PrestadorId
                ORDER BY diasemana, horainicio
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = providerId
            }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QueryAsync<AvailabilityEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilitiesByProviderId");
            throw;
        }
    }

    public async Task<int> UpdateAvailability(
        int userId, AvailabilityEntity entity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.disponibilidades
                SET diasemana = @DiaSemana,
                    horainicio = @HoraInicio,
                    horafin = @HoraFin,
                    fechaactualizacion = NOW()
                WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                UserId = userId, Id = entity.Id,
                DiaSemana = entity.DiaSemana,
                HoraInicio = entity.HoraInicio,
                HoraFin = entity.HoraFin
            }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateAvailability");
            throw;
        }
    }

    public async Task<int> DeleteAvailability(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                DELETE FROM public.disponibilidades
                WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                """;

            CommandDefinition command = new CommandDefinition(
                sql, new { UserId = userId, Id = id }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteAvailability");
            throw;
        }
    }

    public async Task<int> ActivateAvailability(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.disponibilidades
                SET activo = TRUE,
                    fechaactualizacion = NOW()
                WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                """;

            CommandDefinition command = new CommandDefinition(
                sql, new { UserId = userId, Id = id }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateAvailability");
            throw;
        }
    }

    public async Task<int> DeactivateAvailability(
        int userId, int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.disponibilidades
                SET activo = FALSE,
                    fechaactualizacion = NOW()
                WHERE id = @Id AND prestadorid IN (SELECT id FROM public.prestadores WHERE usuarioid = @UserId)
                """;

            CommandDefinition command = new CommandDefinition(
                sql, new { UserId = userId, Id = id }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateAvailability");
            throw;
        }
    }

    public async Task<bool> ExistsAvailability(
        int providerId,
        int dayOfWeek,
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
                    FROM public.disponibilidades
                    WHERE prestadorid = @PrestadorId
                    AND diasemana = @DiaSemana
                    AND activo = TRUE
                    AND horainicio <= @HoraInicio
                    AND horafin >= @HoraFin
                )
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = providerId,
                DiaSemana = dayOfWeek,
                HoraInicio = horaInicio,
                HoraFin = horaFin
            }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QuerySingleAsync<bool>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ExistsAvailability");
            throw;
        }
    }
}