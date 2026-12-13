using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PetCare.Services.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    [JsonIgnore]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public DateTime? FechaActualizacion { get; set; }
}
