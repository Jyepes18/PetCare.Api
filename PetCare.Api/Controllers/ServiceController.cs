using PetCare.Services.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class ServiceController : BaseController
{
    private readonly ILogger<ServiceController> _logger;
    private readonly IServicesServices _servicesServices;

    public ServiceController(ILogger<ServiceController> logger, IServicesServices servicesServices)
    {
        _logger = logger;
        _servicesServices = servicesServices;
    }

    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [HttpPost]
    [Route("insert")]
    public async Task<IActionResult> Insert(
        [FromBody] Service service, CancellationToken ct)
    {
        try
        {
            var result = await _servicesServices.InsertService(GetUserId(), service, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertService");
            throw;
        }
    }

    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetServices(CancellationToken ct)
    {
        try
        {
            var result = await _servicesServices.GetServices(ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetServices");
            throw;
        }
    }

    [HttpGet]
    [Route("get/{id}")]
    public async Task<IActionResult> GetServiceById(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _servicesServices.GetServiceById(id, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetServiceById");
            throw;
        }
    }

    [HttpGet]
    [Route("get/provider/{providerId}")]
    public async Task<IActionResult> GetServicesByProviderId(
        [FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _servicesServices
                .GetServicesByProviderId(providerId, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetServicesByProviderId");
            throw;
        }
    }

    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [HttpPut]
    [Route("update/{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateServiceRequest service,
        CancellationToken ct)
    {
        try
        {
            var result = await _servicesServices.UpdateService(GetUserId(), id, service, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateService");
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
            var result = await _servicesServices.DeleteService(GetUserId(), id, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteService");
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
            var result = await _servicesServices.DeactivateService(GetUserId(), id, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateService");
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
            var result = await _servicesServices.ActivateService(GetUserId(), id, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateService");
            throw;
        }
    }
}