using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class AuthService(IUserRepository users, IPasswordHasher<UserEntity> hasher, JwtSettings settings) : IAuthService
{
    public async Task<Result<LoginResponse, int>> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await users.GetUserByEmail(request.Correo, ct);
        if (user is null || !user.Activo || user.Id <= 0 ||
            !System.Enum.IsDefined((TipoUsuario)user.TipoUsuario) || string.IsNullOrWhiteSpace(user.Nombre) ||
            hasher.VerifyHashedPassword(user, user.Contrasena, request.Contrasena) == PasswordVerificationResult.Failed)
            return Result<LoginResponse, int>.Failure("Correo o contraseña incorrectos", 401);

        var type = (TipoUsuario)user.TipoUsuario;
        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
            new(UserClaims.TipoUsuario, user.TipoUsuario.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.Role, type.ToString()),
            new(ClaimTypes.Name, user.Nombre),
            new(ClaimTypes.Email, user.Correo),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];
        var expires = DateTime.UtcNow.AddMinutes(settings.ExpirationMinutes);
        var credentials = new SigningCredentials(settings.GetSigningKey(), SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(settings.Issuer, settings.Audience, claims, expires: expires, signingCredentials: credentials);
        var token = new JwtSecurityTokenHandler().WriteToken(jwt);
        return Result<LoginResponse, int>.Success(new(token, jwt.ValidTo, user.Id, user.Nombre, user.Correo, type), 200);
    }
}
