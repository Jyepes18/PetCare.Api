using PetCare.Services.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class AvailabilityController : BaseController
{
    private readonly ILogger<AvailabilityController> _logger;
    private readonly IAvailabilityService _availabilityService;

    public AvailabilityController(
        ILogger<AvailabilityController> logger,
        IAvailabilityService availabilityService)
    {
        _logger = logger;
        _availabilityService = availabilityService;
    }

    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [HttpPost]
    [Route("insert")]
    public async Task<IActionResult> Insert(
        [FromBody] Availability availability, CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .InsertAvailability(GetUserId(), availability, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertAvailability");
            throw;
        }
    }

    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetAvailabilities(
        CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .GetAvailabilities(ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilities");
            throw;
        }
    }

    [HttpGet]
    [Route("get/{id}")]
    public async Task<IActionResult> GetAvailabilityById(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .GetAvailabilityById(id, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilityById");
            throw;
        }
    }

    [HttpGet]
    [Route("get/provider/{providerId}")]
    public async Task<IActionResult> GetAvailabilitiesByProviderId(
        [FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .GetAvailabilitiesByProviderId(providerId, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailabilitiesByProviderId");
            throw;
        }
    }

    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [HttpPut]
    [Route("update/{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateAvailabilityRequest availability,
        CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .UpdateAvailability(GetUserId(), id, availability, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateAvailability");
            throw;
        }
    }

    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .DeleteAvailability(GetUserId(), id, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteAvailability");
            throw;
        }
    }

    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [HttpPatch]
    [Route("activate/{id}")]
    public async Task<IActionResult> Activate(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .ActivateAvailability(GetUserId(), id, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateAvailability");
            throw;
        }
    }

    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [HttpPatch]
    [Route("deactivate/{id}")]
    public async Task<IActionResult> Deactivate(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .DeactivateAvailability(GetUserId(), id, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateAvailability");
            throw;
        }
    }

    [HttpGet]
    [Route("slots/provider/{providerId}/service/{serviceId}")]
    public async Task<IActionResult> GetAvailableSlots(
        [FromRoute] int providerId,
        [FromRoute] int serviceId,
        [FromQuery] DateTime fecha,
        CancellationToken ct)
    {
        try
        {
            var result = await _availabilityService
                .GetAvailableSlots(providerId, serviceId, fecha, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAvailableSlots");
            throw;
        }
    }
}