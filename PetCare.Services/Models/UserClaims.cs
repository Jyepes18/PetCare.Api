using System.Security.Claims;
using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public static class UserClaims
{
    public const string TipoUsuario = "TipoUsuario";

    public static int GetUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) && id > 0
            ? id : throw new UnauthorizedAccessException("Identificador de usuario inválido");

    public static TipoUsuario GetUserType(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(TipoUsuario), out var value) && System.Enum.IsDefined((TipoUsuario)value)
            ? (TipoUsuario)value : throw new UnauthorizedAccessException("Tipo de usuario inválido");

    public static string RequiredClaim(this ClaimsPrincipal user, string claim)
    {
        var value = user.FindFirstValue(claim);
        return !string.IsNullOrWhiteSpace(value) ? value : throw new UnauthorizedAccessException("Claim obligatorio inválido");
    }
}
