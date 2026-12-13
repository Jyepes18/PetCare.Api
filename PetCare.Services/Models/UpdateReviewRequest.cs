using System.ComponentModel.DataAnnotations;

namespace PetCare.Services.Models;

public class UpdateReviewRequest
{
    [Range(1, 5, ErrorMessage = "La puntuación debe estar entre 1 y 5")]
    public int Puntuacion { get; set; }

    public string? Comentario { get; set; }
}