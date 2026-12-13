using Microsoft.Extensions.Logging;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Enum;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class PetService : IPetService
{
    private readonly ILogger<PetService> _logger;
    private readonly IPetRepository _petRepository;
    private readonly IUserRepository _userRepository;

    public PetService(ILogger<PetService> logger, IPetRepository petRepository, IUserRepository userRepository)
    {
        _logger = logger;
        _petRepository = petRepository;
        _userRepository = userRepository;
    }

    public async Task<Result<string, int>> InsertPet(Pet pet, CancellationToken ct)
    {
        try
        {
            if (pet.UsuarioId <= 0)
                return Result<string, int>.Failure("Identificador de usuario inválido", 400);

            if (string.IsNullOrWhiteSpace(pet.Nombre) || pet.Nombre.Length > 100)
                return Result<string, int>.Failure("El nombre debe tener entre 1 y 100 caracteres", 400);

            if (string.IsNullOrWhiteSpace(pet.Raza) || pet.Raza.Length > 100)
                return Result<string, int>.Failure("La raza debe tener entre 1 y 100 caracteres", 400);

            if (!System.Enum.IsDefined(pet.TipoMascota))
                return Result<string, int>.Failure("Tipo de mascota inválido", 400);

            if (pet.Edad < 0)
                return Result<string, int>.Failure("La edad debe ser mayor o igual a cero", 400);

            UserEntity? owner = await _userRepository.GetUserById(pet.UsuarioId, ct);
            if (owner is null)
                return Result<string, int>.Failure("No se encontró el propietario", 404);

            PetEntity newPet = new PetEntity()
            {
                UsuarioId = pet.UsuarioId,
                Nombre = pet.Nombre,
                TipoMascota = (int)pet.TipoMascota,
                Raza = pet.Raza,
                Edad = pet.Edad,
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = null
            };

            int resultNewPet = await _petRepository.InsertPet(newPet, ct);
            return resultNewPet > 0
                ? Result<string, int>.Success("Mascota registrada correctamente", 201)
                : Result<string, int>.Failure("No se pudo registrar la mascota", 400);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogError(e, "Foreign key violation in InsertPet");
            return Result<string, int>.Failure("No se encontró el propietario", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertPet");
            throw;
        }
    }

    public async Task<Result<IEnumerable<Pet>, int>> GetPets(int userId, CancellationToken ct)
    {
        try
        {
            if (userId <= 0)
                return Result<IEnumerable<Pet>, int>.Failure("Identificador de usuario inválido", 400);

            IEnumerable<PetEntity> entities = await _petRepository.GetPets(userId, ct);
            List<Pet> pets = entities.Select(entity => new Pet()
            {
                Id = entity.Id,
                UsuarioId = entity.UsuarioId,
                Nombre = entity.Nombre,
                TipoMascota = (TipoMascota)entity.TipoMascota,
                Raza = entity.Raza,
                Edad = entity.Edad,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion
            }).ToList();

            return Result<IEnumerable<Pet>, int>.Success(pets, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetPets");
            throw;
        }
    }

    public async Task<Result<Pet, int>> GetPet(int id, int userId, CancellationToken ct)
    {
        try
        {
            if (id <= 0 || userId <= 0)
                return Result<Pet, int>.Failure("Identificador inválido", 400);

            PetEntity? entity = await _petRepository.GetPet(id, userId, ct);
            if (entity is null)
                return Result<Pet, int>.Failure("No se encontró la mascota", 404);

            Pet pet = new Pet()
            {
                Id = entity.Id,
                UsuarioId = entity.UsuarioId,
                Nombre = entity.Nombre,
                TipoMascota = (TipoMascota)entity.TipoMascota,
                Raza = entity.Raza,
                Edad = entity.Edad,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion
            };

            return Result<Pet, int>.Success(pet, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetPet");
            throw;
        }
    }

    public async Task<Result<string, int>> UpdatePet(int id, Pet pet, CancellationToken ct)
    {
        try
        {
            if (id <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            if (string.IsNullOrWhiteSpace(pet.Nombre) || pet.Nombre.Length > 100)
                return Result<string, int>.Failure("El nombre debe tener entre 1 y 100 caracteres", 400);

            if (string.IsNullOrWhiteSpace(pet.Raza) || pet.Raza.Length > 100)
                return Result<string, int>.Failure("La raza debe tener entre 1 y 100 caracteres", 400);

            if (!System.Enum.IsDefined(pet.TipoMascota))
                return Result<string, int>.Failure("Tipo de mascota inválido", 400);

            if (pet.Edad < 0)
                return Result<string, int>.Failure("La edad debe ser mayor o igual a cero", 400);

            PetEntity updatePet = new PetEntity()
            {
                UsuarioId = pet.UsuarioId,
                Id = id,
                Nombre = pet.Nombre,
                TipoMascota = (int)pet.TipoMascota,
                Raza = pet.Raza,
                Edad = pet.Edad
            };

            int affectedRows = await _petRepository.UpdatePet(updatePet, ct);
            return affectedRows > 0
                ? Result<string, int>.Success("Mascota actualizada correctamente", 200)
                : Result<string, int>.Failure("No se encontró la mascota", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdatePet");
            throw;
        }
    }

    public async Task<Result<string, int>> DeletePet(int id, int userId, CancellationToken ct)
    {
        try
        {
            if (id <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            int affectedRows = await _petRepository.DeletePet(id, userId, ct);
            return affectedRows > 0
                ? Result<string, int>.Success("Mascota eliminada correctamente", 200)
                : Result<string, int>.Failure("No se encontró la mascota", 404);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogError(e, "Foreign key violation in DeletePet");
            return Result<string, int>.Failure("No se puede eliminar la mascota porque tiene registros asociados", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeletePet");
            throw;
        }
    }

    public async Task<Result<string, int>> DeactivatePet(int id, int userId, CancellationToken ct)
    {
        try
        {
            if (id <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            int affectedRows = await _petRepository.DeactivatePet(id, userId, ct);
            return affectedRows > 0
                ? Result<string, int>.Success("Mascota desactivada correctamente", 200)
                : Result<string, int>.Failure("No se encontró la mascota", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivatePet");
            throw;
        }
    }

    public async Task<Result<string, int>> ActivatePet(int id, int userId, CancellationToken ct)
    {
        try
        {
            if (id <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            int affectedRows = await _petRepository.ActivatePet(id, userId, ct);
            return affectedRows > 0
                ? Result<string, int>.Success("Mascota activada correctamente", 200)
                : Result<string, int>.Failure("No se encontró la mascota", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivatePet");
            throw;
        }
    }
}
