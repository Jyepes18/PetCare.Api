using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Moq;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Models;
using PetCare.Services.Services;

namespace PetCare.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly JwtSettings _settings = new()
    {
        SecretKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)),
        Issuer = "PetCare.Api", Audience = "PetCare.Web", ExpirationMinutes = 60
    };
    private readonly LoginRequest _request = new() { Correo = "test@example.com", Contrasena = "test-password" };

    private UserEntity CreateUser(TipoUsuario type)
    {
        return new UserEntity
        {
            Id = 27, Nombre = "Ana", Correo = _request.Correo, TipoUsuario = (int)type,
            Contrasena = new PasswordHasher<User>().HashPassword(new User(), _request.Contrasena)
        };
    }

    [Theory]
    [InlineData(TipoUsuario.Cliente)]
    [InlineData(TipoUsuario.Prestador)]
    public async Task Login_IssuesSignedTokenForStoredIdentity(TipoUsuario type)
    {
        var user = CreateUser(type);
        _users.Setup(x => x.GetUserByEmail(_request.Correo, CancellationToken.None)).ReturnsAsync(user);
        var service = new AuthService(_users.Object, new PasswordHasher<UserEntity>(), _settings);
        var response = await service.Login(_request, CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = handler.ValidateToken(response.Value.Token, new()
        {
            ValidIssuer = _settings.Issuer, ValidAudience = _settings.Audience,
            IssuerSigningKey = _settings.GetSigningKey(), ValidateIssuerSigningKey = true
        }, out var token);
        Assert.Equal(user.Id, principal.GetUserId());
        Assert.Equal(type, principal.GetUserType());
        Assert.Equal(((int)type).ToString(), principal.FindFirstValue(UserClaims.TipoUsuario));
        Assert.True(principal.IsInRole(type.ToString()));
        Assert.Equal(user.Nombre, principal.Identity!.Name);
        Assert.Equal(user.Correo, principal.FindFirstValue(ClaimTypes.Email));
        Assert.True(Guid.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Jti), out _));
        Assert.Equal(token.ValidTo, response.Value.ExpiraUtc);
        Assert.InRange(token.ValidTo, DateTime.UtcNow.AddMinutes(59), DateTime.UtcNow.AddMinutes(60));
    }

    [Theory]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public async Task Login_ReturnsSameFailureForInvalidCredentials(bool exists, bool active, bool correctPassword)
    {
        var user = CreateUser(TipoUsuario.Cliente);
        user.Activo = active;
        if (!correctPassword)
            _request.Contrasena = "incorrect";
        _users.Setup(x => x.GetUserByEmail(_request.Correo, CancellationToken.None)).ReturnsAsync(exists ? user : null);
        var service = new AuthService(_users.Object, new PasswordHasher<UserEntity>(), _settings);

        var result = await service.Login(_request, CancellationToken.None);

        Assert.Equal(401, result.StatusCode);
        Assert.Equal("Correo o contraseña incorrectos", result.Error);
        Assert.Null(result.Value);
    }
}
