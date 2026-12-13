using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using PetCare.Services.Models;

namespace PetCare.Tests.Models;

public class ProviderTests
{
    [Theory]
    [InlineData(150, 20, null, "Paseo", null)]
    [InlineData(0, 20, null, "Paseo", nameof(Provider.NombreNegocio))]
    [InlineData(151, 20, null, "Paseo", nameof(Provider.NombreNegocio))]
    [InlineData(1, 0, null, "Paseo", nameof(Provider.Telefono))]
    [InlineData(1, 21, null, "Paseo", nameof(Provider.Telefono))]
    [InlineData(1, 20, 250, "Paseo", null)]
    [InlineData(1, 20, 251, "Paseo", nameof(Provider.Direccion))]
    [InlineData(1, 20, null, "", nameof(Provider.Descripcion))]
    public void DataAnnotations_ValidateFields(int nameLength, int phoneLength, int? addressLength, string description, string? invalidField)
    {
        // Arrange
        Provider model = new Provider()
        {
            NombreNegocio = new string('a', nameLength),
            Telefono = new string('1', phoneLength),
            Direccion = addressLength.HasValue ? new string('a', addressLength.Value) : null,
            Descripcion = description
        };
        List<ValidationResult> errors = new();

        // Act
        bool valid = Validator.TryValidateObject(model, new ValidationContext(model), errors, true);

        // Assert
        Assert.Equal(invalidField is null, valid);
        if (invalidField is not null)
            Assert.Contains(invalidField, Assert.Single(errors).MemberNames);
    }

    [Fact]
    public void NewProvider_InitializesStateAndHidesDatesFromJson()
    {
        // Arrange
        DateTime before = DateTime.UtcNow;
        Provider model = new Provider { NombreUsuario = "Ana", NombreCategoria = "Paseo" };

        // Act
        JsonElement json = JsonSerializer.SerializeToElement(model);

        // Assert
        Assert.True(model.Activo);
        Assert.Equal(DateTimeKind.Utc, model.FechaCreacion.Kind);
        Assert.InRange(model.FechaCreacion, before, DateTime.UtcNow);
        Assert.Null(model.FechaActualizacion);
        Assert.False(json.TryGetProperty(nameof(model.FechaCreacion), out _));
        Assert.False(json.TryGetProperty(nameof(model.FechaActualizacion), out _));
        Assert.Equal("Ana", json.GetProperty(nameof(model.NombreUsuario)).GetString());
        Assert.Equal("Paseo", json.GetProperty(nameof(model.NombreCategoria)).GetString());
    }
}
