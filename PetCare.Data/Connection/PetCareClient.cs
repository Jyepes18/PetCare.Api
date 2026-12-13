using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace PetCare.Data.Connection;

public class PetCareClient : IPetCareClient
{
    private bool _disposedValue;
    private readonly ILogger<PetCareClient> _logger;

    public NpgsqlConnection Connection { get; }

    public PetCareClient(
        IOptions<PetCareConnection> options,
        ILogger<PetCareClient> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        var connectionString = options.Value.ConnectionString;

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException(
                "La cadena de conexión no está configurada.",
                nameof(options));

        Connection = new NpgsqlConnection(connectionString);

        try
        {
            Connection.Open();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con PostgreSQL.");
            Connection.Dispose();
            throw;
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposedValue)
            return;

        if (disposing)
        {
            Connection.Dispose();
        }

        _disposedValue = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}