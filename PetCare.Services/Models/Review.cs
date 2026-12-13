using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace PetCare.Services.Models;

public class Review
{
    [Range(1, int.MaxValue)]
    public int ReservaId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)]
    public int ClienteId { get; set; }

    [Range(1, 5, ErrorMessage = "La puntuación debe estar entre 1 y 5")]
    public int Puntuacion { get; set; }

    public string? Comentario { get; set; }
}