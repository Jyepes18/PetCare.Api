using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using PetCare.Services.Models;

namespace PetCare.Tests.Models;

public class CategoryTests
{
    [Theory]
    [InlineData(100, null)]
    [InlineData(0, nameof(Category.Nombre))]
    [InlineData(101, nameof(Category.Nombre))]
    public void DataAnnotations_ValidateFields(int nameLength, string? invalidField)
    {
        // Arrange
        Category model = new Category()
        {
            Nombre = new string('a', nameLength)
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
    public void NewCategory_InitializesStateAndHidesDatesFromJson()
    {
        // Arrange
        DateTime before = DateTime.UtcNow;
        Category model = new Category();

        // Act
        JsonElement json = JsonSerializer.SerializeToElement(model);

        // Assert
        Assert.True(model.Activo);
        Assert.Equal(DateTimeKind.Utc, model.FechaCreacion.Kind);
        Assert.InRange(model.FechaCreacion, before, DateTime.UtcNow);
        Assert.Null(model.FechaActualizacion);
        Assert.False(json.TryGetProperty(nameof(model.FechaCreacion), out _));
        Assert.False(json.TryGetProperty(nameof(model.FechaActualizacion), out _));
    }
}
