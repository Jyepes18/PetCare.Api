using Dapper;
using Microsoft.Extensions.Logging;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ILogger<UserRepository> _logger;
    private readonly IPetCareClient _petCareClient;

    public UserRepository(ILogger<UserRepository> logger,  IPetCareClient petCareClient)
    {
        _logger = logger;
        _petCareClient = petCareClient;
    }

    public Task<UserEntity?> GetUserByEmail(string email, CancellationToken ct)
    {
        const string sql = """
            SELECT id, nombre, correo, contrasena, tipousuario, activo
            FROM public.usuarios
            WHERE correo = @Correo
            """;
        var command = new CommandDefinition(sql, new { Correo = email }, cancellationToken: ct);
        return _petCareClient.Connection.QuerySingleOrDefaultAsync<UserEntity>(command);
    }

    public async Task<int> InsertUser(UserEntity userEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                                   INSERT INTO public.usuarios
                                   (
                                       nombre,
                                       correo,
                                       contrasena,
                                       tipousuario,
                                       activo,
                                       fechacreacion,
                                       fechaactualizacion
                                   )
                                   VALUES
                                   (
                                       @Nombre,
                                       @Correo,
                                       @Contrasena,
                                       @TipoUsuario,
                                       @Activo,
                                       @FechaCreacion,
                                       @FechaActualizacion
                                   )
                               """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Nombre = userEntity.Nombre,
                Correo = userEntity.Correo,
                Contrasena = userEntity.Contrasena,
                TipoUsuario = userEntity.TipoUsuario,
                Activo = userEntity.Activo,
                FechaCreacion = userEntity.FechaCreacion,
                FechaActualizacion = userEntity.FechaActualizacion
            }, cancellationToken: ct);
            var result = await _petCareClient.Connection.ExecuteAsync(command);

            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<IEnumerable<UserEntity>> GetUsers(CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT id, nombre, correo, tipousuario, activo, fechacreacion, fechaactualizacion
                FROM public.usuarios
                ORDER BY id DESC
                """;

            CommandDefinition command = new CommandDefinition(sql, cancellationToken: ct);
            var result = await _petCareClient.Connection.QueryAsync<UserEntity>(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<UserEntity?> GetUserById(int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT id, nombre, correo, tipousuario, activo, fechacreacion, fechaactualizacion
                FROM public.usuarios
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(sql, new { Id = id }, cancellationToken: ct);
            var result = await _petCareClient.Connection.QuerySingleOrDefaultAsync<UserEntity>(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> UpdateUser(UserEntity userEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.usuarios
                SET nombre = @Nombre,
                    correo = @Correo,
                    tipousuario = @TipoUsuario,
                    fechaactualizacion = NOW()
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = userEntity.Id,
                Nombre = userEntity.Nombre,
                Correo = userEntity.Correo,
                TipoUsuario = userEntity.TipoUsuario
            }, cancellationToken: ct);
            var result = await _petCareClient.Connection.ExecuteAsync(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> DeleteUser(int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                DELETE FROM public.usuarios
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(sql, new { Id = id }, cancellationToken: ct);
            var result = await _petCareClient.Connection.ExecuteAsync(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> DeactivateUser(int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.usuarios
                SET activo = FALSE, fechaactualizacion = NOW()
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(sql, new { Id = id }, cancellationToken: ct);
            var result = await _petCareClient.Connection.ExecuteAsync(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> ActivateUser(int id, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.usuarios
                SET activo = TRUE, fechaactualizacion = NOW()
                WHERE id = @Id
                """;

            CommandDefinition command = new CommandDefinition(sql, new { Id = id }, cancellationToken: ct);
            var result = await _petCareClient.Connection.ExecuteAsync(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
