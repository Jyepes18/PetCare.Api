using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface IPetRepository
{
    Task<int> InsertPet(PetEntity petEntity, CancellationToken ct);
    Task<IEnumerable<PetEntity>> GetPets(int userId, CancellationToken ct);
    Task<PetEntity?> GetPet(int id, int userId, CancellationToken ct);
    Task<int> UpdatePet(PetEntity petEntity, CancellationToken ct);
    Task<int> DeletePet(int id, int userId, CancellationToken ct);
    Task<int> DeactivatePet(int id, int userId, CancellationToken ct);
    Task<int> ActivatePet(int id, int userId, CancellationToken ct);
}
