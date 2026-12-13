using PetCare.Services.Enum;

namespace PetCare.Services.Models;

public class ReservationResponse
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int MascotaId { get; set; }
    public int PrestadorId { get; set; }
    public int ServicioId { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public decimal Precio { get; set; }
    public ReservationStatus Estado { get; set; }
    public string EstadoString => Estado.ToString();
    public string? Observaciones { get; set; }
    public string? MotivoCancelacion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}