using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IProviderService
{
    Task<Result<string, int>> InsertProvider(Provider provider, CancellationToken ct);
    Task<Result<IEnumerable<Provider>, int>> GetProviders(int? categoryId, string? businessName, bool? active, CancellationToken ct);
    Task<Result<Provider, int>> GetProvider(int providerId, CancellationToken ct);
    Task<Result<Provider, int>> GetProviderByUserId(int userId, CancellationToken ct);
    Task<Result<string, int>> UpdateProvider(int providerId, int userId, Provider provider, CancellationToken ct);
    Task<Result<string, int>> DeleteProvider(int providerId, int userId, CancellationToken ct);
    Task<Result<string, int>> DeactivateProvider(int providerId, int userId, CancellationToken ct);
    Task<Result<string, int>> ActivateProvider(int providerId, int userId, CancellationToken ct);
}
