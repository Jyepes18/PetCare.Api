using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface IAvailabilityRepository
{
    Task<int> InsertAvailability(
        AvailabilityEntity entity, CancellationToken ct);

    Task<IEnumerable<AvailabilityEntity>> GetAvailabilities(
        CancellationToken ct);

    Task<AvailabilityEntity?> GetAvailabilityById(
        int id, CancellationToken ct);

    Task<IEnumerable<AvailabilityEntity>> GetAvailabilitiesByProviderId(
        int providerId, CancellationToken ct);

    Task<int> UpdateAvailability(
        int userId, AvailabilityEntity entity, CancellationToken ct);

    Task<int> DeleteAvailability(int userId, int id, CancellationToken ct);

    Task<int> ActivateAvailability(int userId, int id, CancellationToken ct);

    Task<int> DeactivateAvailability(int userId, int id, CancellationToken ct);

    Task<bool> ExistsAvailability(
        int providerId,
        int dayOfWeek,
        TimeSpan horaInicio,
        TimeSpan horaFin,
        CancellationToken ct);
}