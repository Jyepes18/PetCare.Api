using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IUserService
{
    Task<Result<string, int>> InsertUser(User user, CancellationToken ct);
    Task<Result<IEnumerable<UserResponse>, int>> GetUsers(CancellationToken ct);
    Task<Result<UserResponse, int>> GetUserById(int id, CancellationToken ct);
    Task<Result<string, int>> UpdateUser(int id, UpdateUserRequest user, CancellationToken ct);
    Task<Result<string, int>> DeleteUser(int id, CancellationToken ct);
    Task<Result<string, int>> DeactivateUser(int id, CancellationToken ct);
    Task<Result<string, int>> ActivateUser(int id, CancellationToken ct);
}
