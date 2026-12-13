namespace PetCare.Data.Entities;

public class PetEntity
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int TipoMascota { get; set; }

    public string Raza { get; set; } = string.Empty;

    public int Edad { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
