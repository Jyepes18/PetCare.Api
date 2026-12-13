using PetCare.Services.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class ReservationController : BaseController
{
    private readonly ILogger<ReservationController> _logger;
    private readonly IReservationService _reservationService;

    public ReservationController(
        ILogger<ReservationController> logger,
        IReservationService reservationService)
    {
        _logger = logger;
        _reservationService = reservationService;
    }

    [Authorize(Roles = nameof(TipoUsuario.Cliente))]
    [HttpPost]
    [Route("insert")]
    public async Task<IActionResult> Insert(
        [FromBody] Reservation reservation, CancellationToken ct)
    {
        try
        {
            reservation.ClienteId = GetUserId();
            var result = await _reservationService
                .InsertReservation(reservation, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertReservation");
            throw;
        }
    }

    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetReservations(
        CancellationToken ct)
    {
        try
        {
            var result = await _reservationService.GetReservations(GetUserId(), GetUserType(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservations");
            throw;
        }
    }

    [HttpGet]
    [Route("get/{id}")]
    public async Task<IActionResult> GetReservationById(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _reservationService
                .GetReservationById(id, GetUserId(), GetUserType(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationById");
            throw;
        }
    }

    [HttpGet]
    [Authorize(Roles = nameof(TipoUsuario.Cliente))]
    [Route("get/client")]
    public async Task<IActionResult> GetReservationsByClientId(
        CancellationToken ct)
    {
        try
        {
            var result = await _reservationService
                .GetReservationsByClientId(GetUserId(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationsByClientId");
            throw;
        }
    }

    [HttpGet]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [Route("get/provider")]
    public async Task<IActionResult> GetReservationsByProviderId(
        CancellationToken ct)
    {
        try
        {
            var result = await _reservationService
                .GetReservations(GetUserId(), GetUserType(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReservationsByProviderId");
            throw;
        }
    }

    [HttpPatch]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [Route("confirm/{id}")]
    public async Task<IActionResult> Confirm(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _reservationService
                .ConfirmReservation(id, GetUserId(), GetUserType(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ConfirmReservation");
            throw;
        }
    }

    [HttpPatch]
    [Route("cancel/{id}")]
    public async Task<IActionResult> Cancel(
        [FromRoute] int id,
        [FromBody] CancelReservationRequest reservation,
        CancellationToken ct)
    {
        try
        {
            var result = await _reservationService
                .CancelReservation(id, GetUserId(), GetUserType(), reservation, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in CancelReservation");
            throw;
        }
    }

    [HttpPatch]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [Route("complete/{id}")]
    public async Task<IActionResult> Complete(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _reservationService
                .CompleteReservation(id, GetUserId(), GetUserType(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in CompleteReservation");
            throw;
        }
    }

    [HttpPatch]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [Route("reject/{id}")]
    public async Task<IActionResult> Reject(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _reservationService
                .RejectReservation(id, GetUserId(), GetUserType(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in RejectReservation");
            throw;
        }
    }
}