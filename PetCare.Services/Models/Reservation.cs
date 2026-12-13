using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace PetCare.Services.Models;

public class Reservation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue)]
    public int MascotaId { get; set; }

    [Range(1, int.MaxValue)]
    public int PrestadorId { get; set; }

    [Range(1, int.MaxValue)]
    public int ServicioId { get; set; }

    public DateTime Fecha { get; set; }

    public TimeSpan HoraInicio { get; set; }

    public string? Observaciones { get; set; }
}