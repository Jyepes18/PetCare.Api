using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Enum;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[ApiController]
[Authorize]
public abstract class BaseController : ControllerBase
{
    protected int GetUserId() => User.GetUserId();
    protected TipoUsuario GetUserType() => User.GetUserType();
    protected string GetUserName() => User.RequiredClaim(ClaimTypes.Name);
    protected string GetUserEmail() => User.RequiredClaim(ClaimTypes.Email);
}
