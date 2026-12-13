using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IReviewService
{
    Task<Result<string, int>> InsertReview(
        Review review, CancellationToken ct);

    Task<Result<IEnumerable<ReviewResponse>, int>> GetReviews(
        CancellationToken ct);

    Task<Result<ReviewResponse, int>> GetReviewById(
        int id, CancellationToken ct);

    Task<Result<IEnumerable<ReviewResponse>, int>> GetReviewsByProviderId(
        int providerId, CancellationToken ct);

    Task<Result<IEnumerable<ReviewResponse>, int>> GetReviewsByClientId(
        int clientId, CancellationToken ct);

    Task<Result<ReviewResponse, int>> GetReviewByReservationId(
        int reservationId, CancellationToken ct);

    Task<Result<string, int>> UpdateReview(
        int id, int clientId, UpdateReviewRequest review, CancellationToken ct);

    Task<Result<string, int>> DeleteReview(
        int id, int clientId, CancellationToken ct);

    Task<Result<ProviderRatingResponse, int>> GetAverageRatingByProviderId(
        int providerId, CancellationToken ct);
}