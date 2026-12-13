namespace PetCare.Services.Models;

public class ReviewResponse
{
    public int Id { get; set; }
    public int ReservaId { get; set; }
    public int Puntuacion { get; set; }
    public string? Comentario { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}