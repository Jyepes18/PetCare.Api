using System.ComponentModel.DataAnnotations;
using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public class UpdateUserRequest
{
    public required string Nombre { get; set; }
    [EmailAddress]
    public required string Correo { get; set; }
    public required TipoUsuario TipoUsuario { get; set; }
}
