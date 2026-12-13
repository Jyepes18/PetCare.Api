using Microsoft.Extensions.Logging;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class ReviewService : IReviewService
{
    private readonly ILogger<ReviewService> _logger;
    private readonly IReviewRepository _reviewRepository;
    private readonly IReservationRepository _reservationRepository;

    public ReviewService(
        ILogger<ReviewService> logger,
        IReviewRepository reviewRepository,
        IReservationRepository reservationRepository)
    {
        _logger = logger;
        _reviewRepository = reviewRepository;
        _reservationRepository = reservationRepository;
    }

    public async Task<Result<string, int>> InsertReview(
        Review review, CancellationToken ct)
    {
        try
        {
            if (review.Puntuacion < 1 || review.Puntuacion > 5)
            {
                return Result<string, int>.Failure(
                    "La puntuación debe estar entre 1 y 5", 400);
            }

            ReservationEntity? reservation = await _reservationRepository
                .GetReservationById(review.ReservaId, ct);

            if (reservation is null)
            {
                return Result<string, int>.Failure(
                    "Reserva no encontrada", 404);
            }

            if (reservation.ClienteId != review.ClienteId)
            {
                return Result<string, int>.Failure(
                    "La reserva no pertenece al cliente", 403);
            }

            if (reservation.Estado != (int)ReservationStatus.Completada)
            {
                return Result<string, int>.Failure(
                    "Solo se pueden calificar reservas completadas", 409);
            }

            ReviewEntity? existingReview = await _reviewRepository
                .GetReviewByReservationId(review.ReservaId, ct);

            if (existingReview is not null)
            {
                return Result<string, int>.Failure(
                    "La reserva ya tiene una calificación", 409);
            }

            ReviewEntity entity = new ReviewEntity
            {
                ReservaId = review.ReservaId,
                Puntuacion = review.Puntuacion,
                Comentario = review.Comentario
            };

            int affectedRows = await _reviewRepository
                .InsertReview(entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Calificación registrada correctamente", 201)
                : Result<string, int>.Failure(
                    "No se pudo registrar la calificación", 409);
        }
        catch (PostgresException e) when (
            e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Result<string, int>.Failure(
                "La reserva ya tiene una calificación", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertReview");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ReviewResponse>, int>>
        GetReviews(CancellationToken ct)
    {
        try
        {
            var entities = await _reviewRepository.GetReviews(ct);

            var result = entities.Select(MapReview).ToList();

            return Result<IEnumerable<ReviewResponse>, int>
                .Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviews");
            throw;
        }
    }

    public async Task<Result<ReviewResponse, int>> GetReviewById(
        int id, CancellationToken ct)
    {
        try
        {
            var entity = await _reviewRepository.GetReviewById(id, ct);

            return entity is null
                ? Result<ReviewResponse, int>.Failure(
                    "Calificación no encontrada", 404)
                : Result<ReviewResponse, int>.Success(
                    MapReview(entity), 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewById");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ReviewResponse>, int>>
        GetReviewsByProviderId(int providerId, CancellationToken ct)
    {
        try
        {
            var entities = await _reviewRepository
                .GetReviewsByProviderId(providerId, ct);

            var result = entities.Select(MapReview).ToList();

            return Result<IEnumerable<ReviewResponse>, int>
                .Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewsByProviderId");
            throw;
        }
    }

    public async Task<Result<IEnumerable<ReviewResponse>, int>>
        GetReviewsByClientId(int clientId, CancellationToken ct)
    {
        try
        {
            var entities = await _reviewRepository
                .GetReviewsByClientId(clientId, ct);

            var result = entities.Select(MapReview).ToList();

            return Result<IEnumerable<ReviewResponse>, int>
                .Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewsByClientId");
            throw;
        }
    }

    public async Task<Result<ReviewResponse, int>> GetReviewByReservationId(
        int reservationId, CancellationToken ct)
    {
        try
        {
            var entity = await _reviewRepository
                .GetReviewByReservationId(reservationId, ct);

            return entity is null
                ? Result<ReviewResponse, int>.Failure(
                    "La reserva no tiene una calificación", 404)
                : Result<ReviewResponse, int>.Success(
                    MapReview(entity), 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewByReservationId");
            throw;
        }
    }

    public async Task<Result<string, int>> UpdateReview(
        int id,
        int clientId,
        UpdateReviewRequest review,
        CancellationToken ct)
    {
        try
        {
            if (review.Puntuacion < 1 || review.Puntuacion > 5)
            {
                return Result<string, int>.Failure(
                    "La puntuación debe estar entre 1 y 5", 400);
            }

            var existingReview = await _reviewRepository
                .GetReviewById(id, ct);

            if (existingReview is null)
            {
                return Result<string, int>.Failure(
                    "Calificación no encontrada", 404);
            }

            var reservation = await _reservationRepository
                .GetReservationById(existingReview.ReservaId, ct);

            if (reservation is null || reservation.ClienteId != clientId)
            {
                return Result<string, int>.Failure(
                    "No puede modificar esta calificación", 403);
            }

            ReviewEntity entity = new ReviewEntity
            {
                Id = id,
                Puntuacion = review.Puntuacion,
                Comentario = review.Comentario
            };

            int affectedRows = await _reviewRepository
                .UpdateReview(entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Calificación actualizada correctamente", 200)
                : Result<string, int>.Failure(
                    "Calificación no encontrada", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateReview");
            throw;
        }
    }

    public async Task<Result<string, int>> DeleteReview(
        int id, int clientId, CancellationToken ct)
    {
        try
        {
            var existingReview = await _reviewRepository
                .GetReviewById(id, ct);

            if (existingReview is null)
            {
                return Result<string, int>.Failure(
                    "Calificación no encontrada", 404);
            }

            var reservation = await _reservationRepository
                .GetReservationById(existingReview.ReservaId, ct);

            if (reservation is null || reservation.ClienteId != clientId)
            {
                return Result<string, int>.Failure(
                    "No puede eliminar esta calificación", 403);
            }

            int affectedRows = await _reviewRepository
                .DeleteReview(id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success(
                    "Calificación eliminada correctamente", 200)
                : Result<string, int>.Failure(
                    "Calificación no encontrada", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteReview");
            throw;
        }
    }

    public async Task<Result<ProviderRatingResponse, int>>
        GetAverageRatingByProviderId(
            int providerId, CancellationToken ct)
    {
        try
        {
            var entity = await _reviewRepository
                .GetAverageRatingByProviderId(providerId, ct);

            ProviderRatingResponse result = new ProviderRatingResponse
            {
                PrestadorId = providerId,
                Promedio = entity.Promedio,
                TotalCalificaciones = entity.TotalCalificaciones
            };

            return Result<ProviderRatingResponse, int>
                .Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAverageRatingByProviderId");
            throw;
        }
    }

    private static ReviewResponse MapReview(ReviewEntity entity)
    {
        return new ReviewResponse
        {
            Id = entity.Id,
            ReservaId = entity.ReservaId,
            Puntuacion = entity.Puntuacion,
            Comentario = entity.Comentario,
            FechaCreacion = entity.FechaCreacion,
            FechaActualizacion = entity.FechaActualizacion
        };
    }
}