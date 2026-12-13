using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public class AvailabilityResponse
{
    public int Id { get; set; }
    public int PrestadorId { get; set; }
    public DiaSemana DiaSemana { get; set; }
    public string DiaSemanaString => DiaSemana.ToString();
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}