using PetCare.Data.Entities;

namespace PetCare.Data.Interfaces;

public interface IReservationRepository
{
    Task<int> InsertReservation(
        ReservationEntity reservationEntity, CancellationToken ct);

    Task<IEnumerable<ReservationEntity>> GetReservations(
        int userId, bool isProvider, CancellationToken ct);

    Task<ReservationEntity?> GetOwnedReservation(int id, int userId, bool isProvider, CancellationToken ct);

    Task<ReservationEntity?> GetReservationById(
        int id, CancellationToken ct);

    Task<IEnumerable<ReservationEntity>> GetReservationsByClientId(
        int clientId, CancellationToken ct);

    Task<IEnumerable<ReservationEntity>> GetReservationsByProviderId(
        int providerId, CancellationToken ct);

    Task<bool> ExistsReservationOverlap(
        int providerId,
        DateTime fecha,
        TimeSpan horaInicio,
        TimeSpan horaFin,
        CancellationToken ct);

    Task<int> ConfirmReservation(int id, CancellationToken ct);

    Task<int> CancelReservation(
        int id, string motivoCancelacion, CancellationToken ct);

    Task<int> CompleteReservation(int id, CancellationToken ct);

    Task<int> RejectReservation(int id, CancellationToken ct);
}