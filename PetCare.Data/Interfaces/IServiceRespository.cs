using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface IServiceRespository
{
    Task<int> InsertService(ServiceEntity serviceEntity, CancellationToken ct);
    Task<int> UpdateService(int userId, ServiceEntity serviceEntity, CancellationToken ct);
    Task<ServiceEntity?> GetServiceById(int id, CancellationToken ct);
    Task<IEnumerable<ServiceEntity>> GetServices(CancellationToken ct);
    Task<IEnumerable<ServiceEntity>> GetServicesByProviderId(int providerId, CancellationToken ct);
    Task<int> DeleteService(int userId, int id, CancellationToken ct);
    Task<int> ActivateService(int userId, int id, CancellationToken ct);
    Task<int> DeactivateService(int userId, int id, CancellationToken ct);
}