using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PetCare.Services.Models;

public class Provider
{
    public int Id { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)]
    public int UsuarioId { get; set; }

    public int CategoriaId { get; set; }

    [Required]
    [StringLength(150)]
    public string NombreNegocio { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Direccion { get; set; }

    [Required]
    public string Descripcion { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    [JsonIgnore]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public DateTime? FechaActualizacion { get; set; }

    public string? NombreCategoria { get; set; }

    public string? NombreUsuario { get; set; }
}
