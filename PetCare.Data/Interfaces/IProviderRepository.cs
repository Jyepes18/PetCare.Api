using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface IProviderRepository
{
    Task<int> InsertProvider(ProviderEntity providerEntity, CancellationToken ct);
    Task<IEnumerable<ProviderEntity>> GetProviders(int? categoryId, string? businessName, bool? active, CancellationToken ct);
    Task<ProviderEntity?> GetProvider(int providerId, CancellationToken ct);
    Task<ProviderEntity?> GetProviderByUserId(int userId, CancellationToken ct);
    Task<int> UpdateProvider(ProviderEntity providerEntity, CancellationToken ct);
    Task<int> DeleteProvider(int providerId, int userId, CancellationToken ct);
    Task<int> DeactivateProvider(int providerId, int userId, CancellationToken ct);
    Task<int> ActivateProvider(int providerId, int userId, CancellationToken ct);
    Task<bool> HasServices(int providerId, CancellationToken ct);
    Task<bool> HasReservations(int providerId, CancellationToken ct);
    Task<bool> HasAvailabilities(int providerId, CancellationToken ct);
    Task<bool> HasActiveReservations(int providerId, CancellationToken ct);
}
