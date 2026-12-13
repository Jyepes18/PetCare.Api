using System.ComponentModel.DataAnnotations;

namespace PetCare.Services.Models;

public class UpdateServiceRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99",
        ErrorMessage = "El precio está fuera del rango permitido")]
    public decimal Precio { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "La duración debe ser mayor a cero")]
    public int DuracionMinutos { get; set; }
}