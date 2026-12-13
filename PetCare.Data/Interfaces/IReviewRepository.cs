using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface IReviewRepository
{
    Task<int> InsertReview(
        ReviewEntity entity, CancellationToken ct);

    Task<IEnumerable<ReviewEntity>> GetReviews(
        CancellationToken ct);

    Task<ReviewEntity?> GetReviewById(
        int id, CancellationToken ct);

    Task<IEnumerable<ReviewEntity>> GetReviewsByProviderId(
        int providerId, CancellationToken ct);

    Task<IEnumerable<ReviewEntity>> GetReviewsByClientId(
        int clientId, CancellationToken ct);

    Task<ReviewEntity?> GetReviewByReservationId(
        int reservationId, CancellationToken ct);

    Task<int> UpdateReview(
        ReviewEntity entity, CancellationToken ct);

    Task<int> DeleteReview(int id, CancellationToken ct);

    Task<ProviderRatingEntity> GetAverageRatingByProviderId(
        int providerId, CancellationToken ct);
}