using System.Text.Json.Serialization;

namespace PetCare.Data.Entities;

public class ServiceEntity
{
    public int Id { get; set; }
    public int PrestadorId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int DuracionMinutos { get; set; }
    public bool Activo { get; set; } = true;
    [JsonIgnore] public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    [JsonIgnore]
    public DateTime? FechaActualizacion { get; set; }
}