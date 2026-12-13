using PetCare.Services.Enum;
using PetCare.Services.Models;

namespace PetCare.Services.Interfaces;

public interface IReservationService
{
    Task<Result<string, int>> InsertReservation(
        Reservation reservation, CancellationToken ct);

    Task<Result<IEnumerable<ReservationResponse>, int>> GetReservations(
        int userId, TipoUsuario userType, CancellationToken ct);

    Task<Result<ReservationResponse, int>> GetReservationById(
        int id, int userId, TipoUsuario userType, CancellationToken ct);

    Task<Result<IEnumerable<ReservationResponse>, int>> GetReservationsByClientId(
        int clientId, CancellationToken ct);

    Task<Result<IEnumerable<ReservationResponse>, int>> GetReservationsByProviderId(
        int providerId, CancellationToken ct);

    Task<Result<string, int>> ConfirmReservation(
        int id, int userId, TipoUsuario userType, CancellationToken ct);

    Task<Result<string, int>> CancelReservation(
        int id, int userId, TipoUsuario userType, CancelReservationRequest reservation, CancellationToken ct);

    Task<Result<string, int>> CompleteReservation(
        int id, int userId, TipoUsuario userType, CancellationToken ct);

    Task<Result<string, int>> RejectReservation(
        int id, int userId, TipoUsuario userType, CancellationToken ct);
}