using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public class Availability
{
    public DiaSemana DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}