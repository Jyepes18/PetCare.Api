using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IPetService
{
    Task<Result<string, int>> InsertPet(Pet pet, CancellationToken ct);
    Task<Result<IEnumerable<Pet>, int>> GetPets(int userId, CancellationToken ct);
    Task<Result<Pet, int>> GetPet(int id, int userId, CancellationToken ct);
    Task<Result<string, int>> UpdatePet(int id, Pet pet, CancellationToken ct);
    Task<Result<string, int>> DeletePet(int id, int userId, CancellationToken ct);
    Task<Result<string, int>> DeactivatePet(int id, int userId, CancellationToken ct);
    Task<Result<string, int>> ActivatePet(int id, int userId, CancellationToken ct);
}
