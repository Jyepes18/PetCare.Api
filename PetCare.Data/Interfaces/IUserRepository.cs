using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface IUserRepository
{
    Task<UserEntity?> GetUserByEmail(string email, CancellationToken ct);
    Task<int> InsertUser(UserEntity userEntity, CancellationToken ct);
    Task<IEnumerable<UserEntity>> GetUsers(CancellationToken ct);
    Task<UserEntity?> GetUserById(int id, CancellationToken ct);
    Task<int> UpdateUser(UserEntity userEntity, CancellationToken ct);
    Task<int> DeleteUser(int id, CancellationToken ct);
    Task<int> DeactivateUser(int id, CancellationToken ct);
    Task<int> ActivateUser(int id, CancellationToken ct);
}
