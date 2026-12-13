using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IServicesServices
{
    Task<Result<string, int>> InsertService(int userId, Service service, CancellationToken ct);

    Task<Result<IEnumerable<ServiceResponse>, int>> GetServices(CancellationToken ct);

    Task<Result<ServiceResponse, int>> GetServiceById(int id, CancellationToken ct);

    Task<Result<IEnumerable<ServiceResponse>, int>> GetServicesByProviderId(
        int providerId, CancellationToken ct);

    Task<Result<string, int>> UpdateService(
        int userId, int id, UpdateServiceRequest service, CancellationToken ct);

    Task<Result<string, int>> DeleteService(int userId, int id, CancellationToken ct);

    Task<Result<string, int>> ActivateService(int userId, int id, CancellationToken ct);

    Task<Result<string, int>> DeactivateService(int userId, int id, CancellationToken ct);
}