using Npgsql;

namespace PetCare.Data.Connection;

public interface IPetCareClient : IDisposable
{
    NpgsqlConnection Connection { get; }
}