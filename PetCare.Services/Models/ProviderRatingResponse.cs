namespace PetCare.Services.Models;

public class ProviderRatingResponse
{
    public int PrestadorId { get; set; }
    public decimal Promedio { get; set; }
    public long TotalCalificaciones { get; set; }
}