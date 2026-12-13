using PetCare.Services.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class ProviderController : BaseController
{
    private readonly ILogger<ProviderController> _logger;
    private readonly IProviderService _providerService;

    public ProviderController(ILogger<ProviderController> logger, IProviderService providerService)
    {
        _logger = logger;
        _providerService = providerService;
    }

    [HttpPost]
    [Route("insert")]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [DevelopmentOnly]
    public async Task<IActionResult> Insert([FromBody] Provider provider, CancellationToken ct)
    {
        try
        {
            provider.UsuarioId = GetUserId();
            var result = await _providerService.InsertProvider(provider, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertProvider");
            throw;
        }
    }

    [AllowAnonymous]
    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetProviders([FromQuery] int? categoryId, [FromQuery] string? businessName, [FromQuery] bool? active, CancellationToken ct)
    {
        try
        {
            var result = await _providerService.GetProviders(categoryId, businessName, active, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetProviders");
            throw;
        }
    }

    [AllowAnonymous]
    [HttpGet]
    [Route("get/{providerId}")]
    public async Task<IActionResult> GetProvider([FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _providerService.GetProvider(providerId, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetProvider");
            throw;
        }
    }

    [HttpGet]
    [Route("me")]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [DevelopmentOnly]
    public async Task<IActionResult> GetProviderByUserId(CancellationToken ct)
    {
        try
        {
            var result = await _providerService.GetProviderByUserId(GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetProviderByUserId");
            throw;
        }
    }

    [HttpPut]
    [Route("update/{providerId}")]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [DevelopmentOnly]
    public async Task<IActionResult> Update([FromRoute] int providerId, [FromBody] Provider provider, CancellationToken ct)
    {
        try
        {
            var result = await _providerService.UpdateProvider(providerId, GetUserId(), provider, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateProvider");
            throw;
        }
    }

    [HttpDelete]
    [Route("delete/{providerId}")]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [DevelopmentOnly]
    public async Task<IActionResult> Delete([FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _providerService.DeleteProvider(providerId, GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteProvider");
            throw;
        }
    }

    [HttpPatch]
    [Route("deactivate/{providerId}")]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [DevelopmentOnly]
    public async Task<IActionResult> Deactivate([FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _providerService.DeactivateProvider(providerId, GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateProvider");
            throw;
        }
    }

    [HttpPatch]
    [Route("activate/{providerId}")]
    [Authorize(Roles = nameof(TipoUsuario.Prestador))]
    [DevelopmentOnly]
    public async Task<IActionResult> Activate([FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _providerService.ActivateProvider(providerId, GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateProvider");
            throw;
        }
    }
}
