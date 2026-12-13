using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IAuthService
{
    Task<Result<LoginResponse, int>> Login(LoginRequest request, CancellationToken ct);
}
