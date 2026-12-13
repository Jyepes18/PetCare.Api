using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using Npgsql;
using PetCare.Services.Enum;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class UserService : IUserService
{
    private readonly ILogger<UserService> _logger;
    private readonly IUserRepository _userRepository;
    
    public UserService(ILogger<UserService> logger,  IUserRepository userRepository)
    {
        _logger = logger;
        _userRepository = userRepository;
    }

    public async Task<Result<string, int>> InsertUser(User user, CancellationToken ct)
    {
        try
        {
            UserEntity newUser = new UserEntity()
            {
                Nombre =  user.Nombre,
                Contrasena = new PasswordHasher<User>().HashPassword(user, user.Contrasena),
                Correo = user.Correo,
                TipoUsuario = (int)user.TipoUsuario,
                Activo =  user.Activo,
                FechaCreacion =  user.FechaCreacion,
            };
            
            int resultNewUser = await _userRepository.InsertUser(newUser, ct);
            
            return resultNewUser > 0 
                ? Result<string, int>.Success($"Bienvenido {user.Nombre}", 201)
                : Result<string, int>.Failure("No se pudo registrar", 400);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error inserting user");
            throw;
        }
    }
    

    public async Task<Result<IEnumerable<UserResponse>, int>> GetUsers(CancellationToken ct)
    {
        try
        {
            IEnumerable<UserEntity> entities = await _userRepository.GetUsers(ct);
            List<UserResponse> users = entities.Select(entity => new UserResponse
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Correo = entity.Correo,
                TipoUsuario = (TipoUsuario)entity.TipoUsuario,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion,
            }).ToList();

            return Result<IEnumerable<UserResponse>, int>.Success(users, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetUsers");
            throw;
        }
    }

    public async Task<Result<UserResponse, int>> GetUserById(int id, CancellationToken ct)
    {
        try
        {
            UserEntity? entity = await _userRepository.GetUserById(id, ct);

            return entity is null
                ? Result<UserResponse, int>.Failure("Usuario no encontrado", 404)
                : Result<UserResponse, int>.Success(new UserResponse
                    {
                        Id = entity.Id,
                        Nombre = entity.Nombre,
                        Correo = entity.Correo,
                        TipoUsuario = (TipoUsuario)entity.TipoUsuario,
                        Activo = entity.Activo,
                        FechaCreacion = entity.FechaCreacion,
                        FechaActualizacion = entity.FechaActualizacion,
                    }, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetUserById");
            throw;
        }
    }

    public async Task<Result<string, int>> UpdateUser(int id, UpdateUserRequest user, CancellationToken ct)
    {
        try
        {
            UserEntity entity = new UserEntity
            {
                Id = id,
                Nombre = user.Nombre,
                Correo = user.Correo,
                TipoUsuario = (int)user.TipoUsuario,
            };

            int affectedRows = await _userRepository.UpdateUser(entity, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Usuario actualizado", 200)
                : Result<string, int>.Failure("Usuario no encontrado", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateUser");
            throw;
        }
    }

    public async Task<Result<string, int>> DeleteUser(int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _userRepository.DeleteUser(id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Usuario eliminado", 200)
                : Result<string, int>.Failure("Usuario no encontrado", 404);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogWarning(e, "User deletion blocked by a foreign key");
            return Result<string, int>.Failure("El usuario tiene registros asociados", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteUser");
            throw;
        }
    }

    public async Task<Result<string, int>> DeactivateUser(int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _userRepository.DeactivateUser(id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Usuario desactivado", 200)
                : Result<string, int>.Failure("Usuario no encontrado", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateUser");
            throw;
        }
    }

    public async Task<Result<string, int>> ActivateUser(int id, CancellationToken ct)
    {
        try
        {
            int affectedRows = await _userRepository.ActivateUser(id, ct);

            return affectedRows > 0
                ? Result<string, int>.Success("Usuario activado", 200)
                : Result<string, int>.Failure("Usuario no encontrado", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateUser");
            throw;
        }
    }
}
