using Microsoft.Extensions.Logging;
using PetCare.Services.Enum;
using Npgsql;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Services.Services;

public class ProviderService : IProviderService
{
    private readonly ILogger<ProviderService> _logger;
    private readonly IProviderRepository _providerRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProviderService(
        ILogger<ProviderService> logger,
        IProviderRepository providerRepository,
        IUserRepository userRepository,
        ICategoryRepository categoryRepository)
    {
        _logger = logger;
        _providerRepository = providerRepository;
        _userRepository = userRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<Result<string, int>> InsertProvider(Provider provider, CancellationToken ct)
    {
        try
        {
            if (provider.UsuarioId <= 0)
                return Result<string, int>.Failure("Identificador de usuario inválido", 400);

            if (provider.CategoriaId <= 0)
                return Result<string, int>.Failure("Identificador de categoría inválido", 400);

            if (string.IsNullOrWhiteSpace(provider.NombreNegocio))
                return Result<string, int>.Failure("El nombre del negocio es obligatorio", 400);

            if (string.IsNullOrWhiteSpace(provider.Telefono))
                return Result<string, int>.Failure("El teléfono es obligatorio", 400);

            if (string.IsNullOrWhiteSpace(provider.Descripcion))
                return Result<string, int>.Failure("La descripción es obligatoria", 400);

            if (provider.NombreNegocio.Trim().Length > 150)
                return Result<string, int>.Failure("El nombre del negocio no puede superar los 150 caracteres", 400);

            if (provider.Telefono.Trim().Length > 20)
                return Result<string, int>.Failure("El teléfono no puede superar los 20 caracteres", 400);

            if (provider.Direccion?.Trim().Length > 250)
                return Result<string, int>.Failure("La dirección no puede superar los 250 caracteres", 400);

            UserEntity? user = await _userRepository.GetUserById(provider.UsuarioId, ct);

            if (user is null)
                return Result<string, int>.Failure("No se encontró el usuario", 404);

            if (!user.Activo)
                return Result<string, int>.Failure("El usuario está inactivo", 409);

            if (user.TipoUsuario != (int)TipoUsuario.Prestador)
                return Result<string, int>.Failure("El usuario debe ser de tipo Prestador", 403);

            ProviderEntity? existing = await _providerRepository.GetProviderByUserId(provider.UsuarioId, ct);

            if (existing is not null)
                return Result<string, int>.Failure("El usuario ya tiene un perfil de prestador registrado", 409);

            CategoryEntity? categoryEntity = await _categoryRepository.GetCategory(provider.CategoriaId, ct);

            if (categoryEntity is null)
                return Result<string, int>.Failure("No se encontró la categoría", 404);

            if (!categoryEntity.Activo)
                return Result<string, int>.Failure("La categoría está inactiva", 409);

            ProviderEntity newProvider = new ProviderEntity()
            {
                UsuarioId = provider.UsuarioId,
                CategoriaId = provider.CategoriaId,
                NombreNegocio = provider.NombreNegocio.Trim(),
                Telefono = provider.Telefono.Trim(),
                Direccion = provider.Direccion?.Trim(),
                Descripcion = provider.Descripcion.Trim(),
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = null
            };

            int resultNewProvider = await _providerRepository.InsertProvider(newProvider, ct);

            if (resultNewProvider == 0)
            {
                UserEntity? latestUser = await _userRepository.GetUserById(provider.UsuarioId, ct);
                if (latestUser is null)
                    return Result<string, int>.Failure("No se encontró el usuario", 404);
                if (!latestUser.Activo)
                    return Result<string, int>.Failure("El usuario está inactivo", 409);
                if (latestUser.TipoUsuario != (int)TipoUsuario.Prestador)
                    return Result<string, int>.Failure("El usuario debe ser de tipo Prestador", 403);
                CategoryEntity? latestCategory = await _categoryRepository.GetCategory(provider.CategoriaId, ct);
                if (latestCategory is null)
                    return Result<string, int>.Failure("No se encontró la categoría", 404);
                if (!latestCategory.Activo)
                    return Result<string, int>.Failure("La categoría está inactiva", 409);
            }

            return resultNewProvider > 0
                ? Result<string, int>.Success("Prestador registrado correctamente", 201)
                : Result<string, int>.Failure("No se pudo registrar el prestador", 400);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation &&
            e.ConstraintName == "uq_prestadores_usuarioid")
        {
            _logger.LogError(e, "Database conflict in InsertProvider");
            return Result<string, int>.Failure("El usuario ya tiene un perfil de prestador registrado", 409);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation &&
            e.ConstraintName is "fk_prestadores_usuarios" or "fk_prestadores_categorias")
        {
            _logger.LogError(e, "Database conflict in InsertProvider");
            return Result<string, int>.Failure("No se encontró el usuario o la categoría", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to insert provider :: InsertProvider");
            throw;
        }
    }

    public async Task<Result<IEnumerable<Provider>, int>> GetProviders(int? categoryId, string? businessName, bool? active, CancellationToken ct)
    {
        try
        {
            if (categoryId.HasValue && categoryId.Value <= 0)
                return Result<IEnumerable<Provider>, int>.Failure("Identificador de categoría inválido", 400);

            string? name = string.IsNullOrWhiteSpace(businessName) ? null : businessName.Trim();

            IEnumerable<ProviderEntity> entities = await _providerRepository.GetProviders(categoryId, name, active, ct);
            List<Provider> results = entities.Select(entity => new Provider()
            {
                Id = entity.Id,
                UsuarioId = entity.UsuarioId,
                CategoriaId = entity.CategoriaId,
                NombreNegocio = entity.NombreNegocio,
                Telefono = entity.Telefono,
                Direccion = entity.Direccion,
                Descripcion = entity.Descripcion,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion,
                NombreCategoria = entity.NombreCategoria,
                NombreUsuario = entity.NombreUsuario
            }).ToList();

            return Result<IEnumerable<Provider>, int>.Success(results, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to get providers :: GetProviders");
            throw;
        }
    }

    public async Task<Result<Provider, int>> GetProvider(int providerId, CancellationToken ct)
    {
        try
        {
            if (providerId <= 0)
                return Result<Provider, int>.Failure("Identificador inválido", 400);

            ProviderEntity? entity = await _providerRepository.GetProvider(providerId, ct);

            if (entity is null)
                return Result<Provider, int>.Failure("No se encontró el prestador", 404);

            Provider result = new Provider()
            {
                Id = entity.Id,
                UsuarioId = entity.UsuarioId,
                CategoriaId = entity.CategoriaId,
                NombreNegocio = entity.NombreNegocio,
                Telefono = entity.Telefono,
                Direccion = entity.Direccion,
                Descripcion = entity.Descripcion,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion,
                NombreCategoria = entity.NombreCategoria,
                NombreUsuario = entity.NombreUsuario
            };

            return Result<Provider, int>.Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to get provider :: GetProvider");
            throw;
        }
    }

    public async Task<Result<Provider, int>> GetProviderByUserId(int userId, CancellationToken ct)
    {
        try
        {
            if (userId <= 0)
                return Result<Provider, int>.Failure("Identificador inválido", 400);

            ProviderEntity? entity = await _providerRepository.GetProviderByUserId(userId, ct);

            if (entity is null)
                return Result<Provider, int>.Failure("No se encontró el prestador", 404);

            Provider result = new Provider()
            {
                Id = entity.Id,
                UsuarioId = entity.UsuarioId,
                CategoriaId = entity.CategoriaId,
                NombreNegocio = entity.NombreNegocio,
                Telefono = entity.Telefono,
                Direccion = entity.Direccion,
                Descripcion = entity.Descripcion,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion,
                FechaActualizacion = entity.FechaActualizacion,
                NombreCategoria = entity.NombreCategoria,
                NombreUsuario = entity.NombreUsuario
            };

            return Result<Provider, int>.Success(result, 200);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to get provider by user id :: GetProviderByUserId");
            throw;
        }
    }

    public async Task<Result<string, int>> UpdateProvider(int providerId, int userId, Provider provider, CancellationToken ct)
    {
        try
        {
            if (providerId <= 0 || userId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            ProviderEntity? current = await _providerRepository.GetProviderByUserId(userId, ct);

            if (current is null || current.Id != providerId)
                return Result<string, int>.Failure("No se encontró el prestador", 404);

            if (provider.CategoriaId <= 0)
                return Result<string, int>.Failure("Identificador de categoría inválido", 400);

            if (string.IsNullOrWhiteSpace(provider.NombreNegocio))
                return Result<string, int>.Failure("El nombre del negocio es obligatorio", 400);

            if (string.IsNullOrWhiteSpace(provider.Telefono))
                return Result<string, int>.Failure("El teléfono es obligatorio", 400);

            if (string.IsNullOrWhiteSpace(provider.Descripcion))
                return Result<string, int>.Failure("La descripción es obligatoria", 400);

            if (provider.NombreNegocio.Trim().Length > 150)
                return Result<string, int>.Failure("El nombre del negocio no puede superar los 150 caracteres", 400);

            if (provider.Telefono.Trim().Length > 20)
                return Result<string, int>.Failure("El teléfono no puede superar los 20 caracteres", 400);

            if (provider.Direccion?.Trim().Length > 250)
                return Result<string, int>.Failure("La dirección no puede superar los 250 caracteres", 400);

            CategoryEntity? categoryEntity = await _categoryRepository.GetCategory(provider.CategoriaId, ct);

            if (categoryEntity is null)
                return Result<string, int>.Failure("No se encontró la categoría", 404);

            if (!categoryEntity.Activo)
                return Result<string, int>.Failure("La categoría está inactiva", 409);

            ProviderEntity updateProvider = new ProviderEntity()
            {
                Id = providerId,
                UsuarioId = userId,
                CategoriaId = provider.CategoriaId,
                NombreNegocio = provider.NombreNegocio.Trim(),
                Telefono = provider.Telefono.Trim(),
                Direccion = provider.Direccion?.Trim(),
                Descripcion = provider.Descripcion.Trim()
            };

            int resultUpdateProvider = await _providerRepository.UpdateProvider(updateProvider, ct);

            if (resultUpdateProvider == 0)
            {
                CategoryEntity? latestCategory = await _categoryRepository.GetCategory(provider.CategoriaId, ct);
                if (latestCategory is null)
                    return Result<string, int>.Failure("No se encontró la categoría", 404);
                if (!latestCategory.Activo)
                    return Result<string, int>.Failure("La categoría está inactiva", 409);
            }

            return resultUpdateProvider > 0
                ? Result<string, int>.Success("Prestador actualizado correctamente", 200)
                : Result<string, int>.Failure("No se encontró el prestador", 404);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation &&
            e.ConstraintName is "fk_prestadores_usuarios" or "fk_prestadores_categorias")
        {
            _logger.LogError(e, "Database conflict in UpdateProvider");
            return Result<string, int>.Failure("No se encontró el usuario o la categoría", 404);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to update provider :: UpdateProvider");
            throw;
        }
    }

    public async Task<Result<string, int>> DeleteProvider(int providerId, int userId, CancellationToken ct)
    {
        try
        {
            if (providerId <= 0 || userId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            ProviderEntity? current = await _providerRepository.GetProviderByUserId(userId, ct);

            if (current is null || current.Id != providerId)
                return Result<string, int>.Failure("No se encontró el prestador", 404);

            if (await _providerRepository.HasServices(providerId, ct) ||
                await _providerRepository.HasReservations(providerId, ct) ||
                await _providerRepository.HasAvailabilities(providerId, ct))
                return Result<string, int>.Failure("No se puede eliminar el prestador porque tiene registros asociados. Debe desactivarlo", 409);

            int resultDeleteProvider = await _providerRepository.DeleteProvider(providerId, userId, ct);

            return resultDeleteProvider > 0
                ? Result<string, int>.Success("Prestador eliminado correctamente", 200)
                : Result<string, int>.Failure("No se encontró el prestador", 404);
        }
        catch (System.Data.ConstraintException e)
        {
            _logger.LogError(e, "Unable to verify provider relationships :: DeleteProvider");
            return Result<string, int>.Failure("No se pueden verificar los registros asociados al prestador", 409);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            _logger.LogError(e, "Database conflict in DeleteProvider");
            return Result<string, int>.Failure("No se puede eliminar el prestador porque tiene registros asociados. Debe desactivarlo", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to delete provider :: DeleteProvider");
            throw;
        }
    }

    public async Task<Result<string, int>> DeactivateProvider(int providerId, int userId, CancellationToken ct)
    {
        try
        {
            if (providerId <= 0 || userId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            ProviderEntity? current = await _providerRepository.GetProviderByUserId(userId, ct);

            if (current is null || current.Id != providerId)
                return Result<string, int>.Failure("No se encontró el prestador", 404);

            if (!current.Activo)
                return Result<string, int>.Failure("El prestador ya está desactivado", 409);

            if (await _providerRepository.HasActiveReservations(providerId, ct))
                return Result<string, int>.Failure("No se puede desactivar el prestador porque tiene reservas pendientes o confirmadas", 409);

            int resultDeactivateProvider = await _providerRepository.DeactivateProvider(providerId, userId, ct);

            if (resultDeactivateProvider == 0)
            {
                current = await _providerRepository.GetProviderByUserId(userId, ct);
                if (current is null || current.Id != providerId)
                    return Result<string, int>.Failure("No se encontró el prestador", 404);
            }

            return resultDeactivateProvider > 0
                ? Result<string, int>.Success("Prestador desactivado correctamente", 200)
                : Result<string, int>.Failure("No se pudo desactivar el prestador", 409);
        }
        catch (System.Data.ConstraintException e)
        {
            _logger.LogError(e, "Unable to verify reservations :: DeactivateProvider");
            return Result<string, int>.Failure("No se pueden verificar las reservas del prestador", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to deactivate provider :: DeactivateProvider");
            throw;
        }
    }

    public async Task<Result<string, int>> ActivateProvider(int providerId, int userId, CancellationToken ct)
    {
        try
        {
            if (providerId <= 0 || userId <= 0)
                return Result<string, int>.Failure("Identificador inválido", 400);

            ProviderEntity? current = await _providerRepository.GetProviderByUserId(userId, ct);

            if (current is null || current.Id != providerId)
                return Result<string, int>.Failure("No se encontró el prestador", 404);

            if (current.Activo)
                return Result<string, int>.Failure("El prestador ya está activo", 409);

            UserEntity? user = await _userRepository.GetUserById(userId, ct);

            if (user is null)
                return Result<string, int>.Failure("No se encontró el usuario", 404);

            if (!user.Activo)
                return Result<string, int>.Failure("El usuario está inactivo", 409);

            if (user.TipoUsuario != (int)TipoUsuario.Prestador)
                return Result<string, int>.Failure("El usuario debe ser de tipo Prestador", 403);

            CategoryEntity? categoryEntity = await _categoryRepository.GetCategory(current.CategoriaId, ct);

            if (categoryEntity is null)
                return Result<string, int>.Failure("No se encontró la categoría", 404);

            if (!categoryEntity.Activo)
                return Result<string, int>.Failure("La categoría está inactiva", 409);

            int resultActivateProvider = await _providerRepository.ActivateProvider(providerId, userId, ct);

            if (resultActivateProvider == 0)
            {
                current = await _providerRepository.GetProviderByUserId(userId, ct);
                if (current is null || current.Id != providerId)
                    return Result<string, int>.Failure("No se encontró el prestador", 404);
            }

            return resultActivateProvider > 0
                ? Result<string, int>.Success("Prestador activado correctamente", 200)
                : Result<string, int>.Failure("No se pudo activar el prestador", 409);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error to activate provider :: ActivateProvider");
            throw;
        }
    }
}
