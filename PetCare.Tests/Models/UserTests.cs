using System.ComponentModel.DataAnnotations;
using PetCare.Services.Models;

namespace PetCare.Tests.Models;

public class UserTests
{
    [Fact]
    public void NewUser_IsActiveWithUtcCreationDate()
    {
        // Arrange
        DateTime before = DateTime.UtcNow;

        // Act
        User user = new User();

        // Assert
        Assert.True(user.Activo);
        Assert.Null(user.FechaActualizacion);
        Assert.Equal(DateTimeKind.Utc, user.FechaCreacion.Kind);
        Assert.InRange(user.FechaCreacion, before, DateTime.UtcNow);
    }

    [Theory]
    [InlineData("ana@example.com", true)]
    [InlineData("correo-invalido", false)]
    public void EmailValidation_ChecksEmailFormat(string email, bool expected)
    {
        // Arrange
        User user = new User { Correo = email };
        List<ValidationResult> errors = new();

        // Act
        bool valid = Validator.TryValidateObject(user, new ValidationContext(user), errors, true);

        // Assert
        Assert.Equal(expected, valid);
        if (!expected)
            Assert.Contains(nameof(User.Correo), Assert.Single(errors).MemberNames);
    }
}
