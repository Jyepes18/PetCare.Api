using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public record LoginResponse(string Token, DateTime ExpiraUtc, int Id, string Nombre, string Correo, TipoUsuario TipoUsuario);
