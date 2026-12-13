using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace PetCare.Services.Models;

public class JwtSettings
{
    public required string SecretKey { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public int ExpirationMinutes { get; init; }

    public SymmetricSecurityKey GetSigningKey() => new(Encoding.UTF8.GetBytes(SecretKey));
}
