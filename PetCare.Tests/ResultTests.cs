using PetCare.Services;

namespace PetCare.Tests;

public class ResultTests
{
    [Fact]
    public void Success_StoresValueAndStatus()
    {
        // Arrange
        string value = "Usuario actualizado";

        // Act
        var result = Result<string, int>.Success(value, 200);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(value, result.Value);
        Assert.Null(result.Error);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public void Failure_StoresErrorAndStatus()
    {
        // Arrange
        string error = "Usuario no encontrado";

        // Act
        var result = Result<string, int>.Failure(error, 404);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal(error, result.Error);
        Assert.Equal(404, result.StatusCode);
    }
}
