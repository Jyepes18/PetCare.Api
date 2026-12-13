using System.ComponentModel.DataAnnotations;

namespace PetCare.Services.Models;

public class LoginRequest
{
    [Required, EmailAddress]
    public required string Correo { get; set; }
    [Required]
    public required string Contrasena { get; set; }
}
