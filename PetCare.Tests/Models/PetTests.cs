using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using PetCare.Services.Enum;
using PetCare.Services.Models;

namespace PetCare.Tests.Models;

public class PetTests
{
    [Fact]
    public void NewPet_IsActiveWithUtcCreationDate()
    {
        // Arrange
        DateTime before = DateTime.UtcNow;

        // Act
        Pet pet = new Pet();

        // Assert
        Assert.True(pet.Activo);
        Assert.Null(pet.FechaActualizacion);
        Assert.Equal(DateTimeKind.Utc, pet.FechaCreacion.Kind);
        Assert.InRange(pet.FechaCreacion, before, DateTime.UtcNow);
    }

    [Theory]
    [InlineData(100, 100, 0, null)]
    [InlineData(0, 10, 1, nameof(Pet.Nombre))]
    [InlineData(101, 10, 1, nameof(Pet.Nombre))]
    [InlineData(10, 0, 1, nameof(Pet.Raza))]
    [InlineData(10, 101, 1, nameof(Pet.Raza))]
    [InlineData(10, 10, -1, nameof(Pet.Edad))]
    public void DataAnnotations_ValidatePet(int nameLength, int breedLength, int age, string? invalidProperty)
    {
        // Arrange
        Pet pet = new Pet
        {
            Nombre = new string('a', nameLength),
            Raza = new string('b', breedLength),
            TipoMascota = TipoMascota.Gato,
            Edad = age
        };
        List<ValidationResult> errors = new();

        // Act
        bool valid = Validator.TryValidateObject(pet, new ValidationContext(pet), errors, true);

        // Assert
        Assert.Equal(invalidProperty is null, valid);
        if (invalidProperty is not null)
            Assert.Contains(invalidProperty, Assert.Single(errors).MemberNames);
    }

    [Theory]
    [InlineData(TipoMascota.Perro, 1)]
    [InlineData(TipoMascota.Gato, 2)]
    [InlineData(TipoMascota.Otro, 3)]
    public void PetType_MatchesDatabaseValue(TipoMascota type, int expected)
    {
        // Arrange
        TipoMascota petType = type;

        // Act
        int value = (int)petType;

        // Assert
        Assert.Equal(expected, value);
    }

    [Fact]
    public void SerializePet_OmitsBothDates()
    {
        // Arrange
        Pet pet = new Pet { FechaActualizacion = DateTime.UtcNow };

        // Act
        JsonElement json = JsonSerializer.SerializeToElement(pet);

        // Assert
        Assert.False(json.TryGetProperty(nameof(Pet.FechaCreacion), out _));
        Assert.False(json.TryGetProperty(nameof(Pet.FechaActualizacion), out _));
    }
}
