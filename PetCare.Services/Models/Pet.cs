using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public class Pet
{
    public int Id { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)]
    public int UsuarioId { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public TipoMascota TipoMascota { get; set; }

    [Required]
    [StringLength(100)]
    public string Raza { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Edad { get; set; }

    public bool Activo { get; set; } = true;

    [JsonIgnore]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public DateTime? FechaActualizacion { get; set; }
}
