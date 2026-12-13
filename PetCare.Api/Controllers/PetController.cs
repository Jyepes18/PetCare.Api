using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class PetController : BaseController
{
    private readonly ILogger<PetController> _logger;
    private readonly IPetService _petService;

    public PetController(ILogger<PetController> logger, IPetService petService)
    {
        _logger = logger;
        _petService = petService;
    }

    [HttpPost]
    [Route("insert")]
    public async Task<IActionResult> Insert([FromBody] Pet pet, CancellationToken ct)
    {
        try
        {
            pet.UsuarioId = GetUserId();
            var result = await _petService.InsertPet(pet, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertPet");
            throw;
        }
    }

    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetPets(CancellationToken ct)
    {
        try
        {
            var result = await _petService.GetPets(GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetPets");
            throw;
        }
    }

    [HttpGet]
    [Route("get/{id}")]
    public async Task<IActionResult> GetPet([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _petService.GetPet(id, GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetPet");
            throw;
        }
    }

    [HttpPut]
    [Route("update/{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Pet pet, CancellationToken ct)
    {
        try
        {
            pet.UsuarioId = GetUserId();
            var result = await _petService.UpdatePet(id, pet, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdatePet");
            throw;
        }
    }

    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _petService.DeletePet(id, GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeletePet");
            throw;
        }
    }

    [HttpPatch]
    [Route("deactivate/{id}")]
    public async Task<IActionResult> Deactivate([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _petService.DeactivatePet(id, GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivatePet");
            throw;
        }
    }

    [HttpPatch]
    [Route("activate/{id}")]
    public async Task<IActionResult> Activate([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _petService.ActivatePet(id, GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivatePet");
            throw;
        }
    }
}
