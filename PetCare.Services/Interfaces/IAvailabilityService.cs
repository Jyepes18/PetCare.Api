using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IAvailabilityService
{
    Task<Result<string, int>> InsertAvailability(
        int userId, Availability availability, CancellationToken ct);

    Task<Result<IEnumerable<AvailabilityResponse>, int>> GetAvailabilities(
        CancellationToken ct);

    Task<Result<AvailabilityResponse, int>> GetAvailabilityById(
        int id, CancellationToken ct);

    Task<Result<IEnumerable<AvailabilityResponse>, int>>
        GetAvailabilitiesByProviderId(int providerId, CancellationToken ct);

    Task<Result<string, int>> UpdateAvailability(
        int userId, int id, UpdateAvailabilityRequest availability, CancellationToken ct);

    Task<Result<string, int>> DeleteAvailability(
        int userId, int id, CancellationToken ct);

    Task<Result<string, int>> ActivateAvailability(
        int userId, int id, CancellationToken ct);

    Task<Result<string, int>> DeactivateAvailability(
        int userId, int id, CancellationToken ct);

    Task<Result<IEnumerable<AvailableSlotResponse>, int>> GetAvailableSlots(
        int providerId, int serviceId, DateTime fecha, CancellationToken ct);
}