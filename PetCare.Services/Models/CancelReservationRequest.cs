using System.ComponentModel.DataAnnotations;

namespace PetCare.Services.Models;

public class CancelReservationRequest
{
    [Required(ErrorMessage = "El motivo de cancelación es obligatorio")]
    public string MotivoCancelacion { get; set; } = string.Empty;
}