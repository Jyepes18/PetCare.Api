using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public class UpdateAvailabilityRequest
{
    public DiaSemana DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}