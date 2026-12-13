using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public class User
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    [EmailAddress]
    public string Correo { get; set; }
    public string Contrasena { get; set; }
    public TipoUsuario TipoUsuario { get; set; }
    public bool Activo { get; set; } = true;
    [JsonIgnore] public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    [JsonIgnore]
    public DateTime? FechaActualizacion { get; set; } = null;
}