using Dapper;
using Microsoft.Extensions.Logging;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly ILogger<ReviewRepository> _logger;
    private readonly IPetCareClient _petCareClient;

    public ReviewRepository(
        ILogger<ReviewRepository> logger,
        IPetCareClient petCareClient)
    {
        _logger = logger;
        _petCareClient = petCareClient;
    }

    public async Task<int> InsertReview(
        ReviewEntity entity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                INSERT INTO public.calificaciones
                (
                    reservaid,
                    puntuacion,
                    comentario
                )
                SELECT id,
                       @Puntuacion,
                       @Comentario
                FROM public.reservas
                WHERE id = @ReservaId
                AND estado = 4
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                ReservaId = entity.ReservaId,
                Puntuacion = entity.Puntuacion,
                Comentario = entity.Comentario
            }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertReview");
            throw;
        }
    }

    public async Task<IEnumerable<ReviewEntity>> GetReviews(
        CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.calificaciones
                ORDER BY id DESC
                """;

            CommandDefinition command = new CommandDefinition(
                sql, cancellationToken: ct);

            return await _petCareClient.Connection
                .QueryAsync<ReviewEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviews");
            throw;
        }
    }

    public async Task<ReviewEntity?> GetReviewById(
        int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.calificaciones
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(
                sql, new { Id = id }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QuerySingleOrDefaultAsync<ReviewEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewById");
            throw;
        }
    }

    public async Task<IEnumerable<ReviewEntity>> GetReviewsByProviderId(
        int providerId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT c.*
                FROM public.calificaciones c
                INNER JOIN public.reservas r
                    ON c.reservaid = r.id
                WHERE r.prestadorid = @PrestadorId
                ORDER BY c.id DESC
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = providerId
            }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QueryAsync<ReviewEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewsByProviderId");
            throw;
        }
    }

    public async Task<IEnumerable<ReviewEntity>> GetReviewsByClientId(
        int clientId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT c.*
                FROM public.calificaciones c
                INNER JOIN public.reservas r
                    ON c.reservaid = r.id
                WHERE r.clienteid = @ClienteId
                ORDER BY c.id DESC
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                ClienteId = clientId
            }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QueryAsync<ReviewEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewsByClientId");
            throw;
        }
    }

    public async Task<ReviewEntity?> GetReviewByReservationId(
        int reservationId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT *
                FROM public.calificaciones
                WHERE reservaid = @ReservaId
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                ReservaId = reservationId
            }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QuerySingleOrDefaultAsync<ReviewEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewByReservationId");
            throw;
        }
    }

    public async Task<int> UpdateReview(
        ReviewEntity entity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.calificaciones
                SET puntuacion = @Puntuacion,
                    comentario = @Comentario,
                    fechaactualizacion = NOW()
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = entity.Id,
                Puntuacion = entity.Puntuacion,
                Comentario = entity.Comentario
            }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateReview");
            throw;
        }
    }

    public async Task<int> DeleteReview(int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                DELETE FROM public.calificaciones
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(
                sql, new { Id = id }, cancellationToken: ct);

            return await _petCareClient.Connection.ExecuteAsync(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteReview");
            throw;
        }
    }

    public async Task<ProviderRatingEntity> GetAverageRatingByProviderId(
        int providerId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT COALESCE(ROUND(AVG(c.puntuacion), 2), 0)
                           AS Promedio,
                       COUNT(*) AS TotalCalificaciones
                FROM public.calificaciones c
                INNER JOIN public.reservas r
                    ON c.reservaid = r.id
                WHERE r.prestadorid = @PrestadorId
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                PrestadorId = providerId
            }, cancellationToken: ct);

            return await _petCareClient.Connection
                .QuerySingleAsync<ProviderRatingEntity>(command);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAverageRatingByProviderId");
            throw;
        }
    }
}