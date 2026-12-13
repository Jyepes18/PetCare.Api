using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class UserController : BaseController
{
    private readonly ILogger<UserController> _logger;
    private readonly IUserService _userService;

    public UserController(ILogger<UserController> logger, IUserService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    [HttpPost]
    [AllowAnonymous]
    [Route("insert")]
    public async Task<IActionResult> Insert([FromBody] User user, CancellationToken ct)
    {
        try
        {
            var newUser = await _userService.InsertUser(user, ct);
            return StatusCode(newUser.StatusCode, newUser);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error inserting user");
            throw;
        }
    }

    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetUsers(CancellationToken ct)
    {
        try
        {
            var result = await _userService.GetUsers(ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetUsers");
            throw;
        }
    }

    [HttpGet]
    [Route("me")]
    public async Task<IActionResult> GetUserById(CancellationToken ct)
    {
        try
        {
            var result = await _userService.GetUserById(GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetUserById");
            throw;
        }
    }

    [HttpPut]
    [Route("update")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequest user, CancellationToken ct)
    {
        try
        {
            var result = await _userService.UpdateUser(GetUserId(), user, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateUser");
            throw;
        }
    }

    [HttpDelete]
    [Route("delete")]
    public async Task<IActionResult> DeleteUser(CancellationToken ct)
    {
        try
        {
            var result = await _userService.DeleteUser(GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteUser");
            throw;
        }
    }

    [HttpPatch]
    [Route("deactivate")]
    public async Task<IActionResult> DeactivateUser(CancellationToken ct)
    {
        try
        {
            var result = await _userService.DeactivateUser(GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateUser");
            throw;
        }
    }

    [HttpPatch]
    [Route("activate")]
    public async Task<IActionResult> ActivateUser(CancellationToken ct)
    {
        try
        {
            var result = await _userService.ActivateUser(GetUserId(), ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateUser");
            throw;
        }
    }
}
