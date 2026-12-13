using Dapper;
using Microsoft.Extensions.Logging;
using PetCare.Data.Connection;
using PetCare.Data.Entities;
using PetCare.Data.Interfaces;

namespace PetCare.Data.Repositories;

public class PetRepository : IPetRepository
{
    private readonly ILogger<PetRepository> _logger;
    private readonly IPetCareClient _petCareClient;

    public PetRepository(ILogger<PetRepository> logger, IPetCareClient petCareClient)
    {
        _logger = logger;
        _petCareClient = petCareClient;
    }

    public async Task<int> InsertPet(PetEntity petEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                INSERT INTO public.mascotas
                    (usuarioid, nombre, tipomascota, raza, edad, activo, fechacreacion, fechaactualizacion)
                VALUES
                    (@UsuarioId, @Nombre, @TipoMascota, @Raza, @Edad, @Activo, @FechaCreacion, @FechaActualizacion)
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                UsuarioId = petEntity.UsuarioId,
                Nombre = petEntity.Nombre,
                TipoMascota = petEntity.TipoMascota,
                Raza = petEntity.Raza,
                Edad = petEntity.Edad,
                Activo = petEntity.Activo,
                FechaCreacion = petEntity.FechaCreacion,
                FechaActualizacion = petEntity.FechaActualizacion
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

    public async Task<IEnumerable<PetEntity>> GetPets(int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT id, usuarioid, nombre, tipomascota, raza, edad, activo, fechacreacion, fechaactualizacion
                FROM public.mascotas
                WHERE usuarioid = @UsuarioId
                ORDER BY id DESC
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                UsuarioId = userId
            }, cancellationToken: ct);
            var result = await _petCareClient.Connection.QueryAsync<PetEntity>(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<PetEntity?> GetPet(int id, int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                SELECT id, usuarioid, nombre, tipomascota, raza, edad, activo, fechacreacion, fechaactualizacion
                FROM public.mascotas
                WHERE id = @Id AND usuarioid = @UsuarioId
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id,
                UsuarioId = userId
            }, cancellationToken: ct);
            var result = await _petCareClient.Connection.QuerySingleOrDefaultAsync<PetEntity>(command);
            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> UpdatePet(PetEntity petEntity, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.mascotas
                SET nombre = @Nombre,
                    tipomascota = @TipoMascota,
                    raza = @Raza,
                    edad = @Edad,
                    fechaactualizacion = NOW()
                WHERE id = @Id AND usuarioid = @UsuarioId
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = petEntity.Id,
                petEntity.UsuarioId,
                Nombre = petEntity.Nombre,
                TipoMascota = petEntity.TipoMascota,
                Raza = petEntity.Raza,
                Edad = petEntity.Edad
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

    public async Task<int> DeletePet(int id, int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                DELETE FROM public.mascotas
                WHERE id = @Id AND usuarioid = @UsuarioId
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id,
                UsuarioId = userId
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

    public async Task<int> DeactivatePet(int id, int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.mascotas
                SET activo = FALSE, fechaactualizacion = NOW()
                WHERE id = @Id AND usuarioid = @UsuarioId
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id,
                UsuarioId = userId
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

    public async Task<int> ActivatePet(int id, int userId, CancellationToken ct)
    {
        try
        {
            const string sql = """
                UPDATE public.mascotas
                SET activo = TRUE, fechaactualizacion = NOW()
                WHERE id = @Id AND usuarioid = @UsuarioId
                """;

            CommandDefinition command = new CommandDefinition(sql, new
            {
                Id = id,
                UsuarioId = userId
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
}
