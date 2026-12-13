using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class CategoryController : BaseController
{
    private readonly ILogger<CategoryController> _logger;
    private readonly ICategoryService _categoryService;

    public CategoryController(ILogger<CategoryController> logger, ICategoryService categoryService)
    {
        _logger = logger;
        _categoryService = categoryService;
    }

    [HttpPost]
    [Route("insert")]
    [DevelopmentOnly]
    public async Task<IActionResult> Insert([FromBody] Category category, CancellationToken ct)
    {
        try
        {
            var result = await _categoryService.InsertCategory(category, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertCategory");
            throw;
        }
    }

    [AllowAnonymous]
    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetCategories([FromQuery] bool? active, CancellationToken ct)
    {
        try
        {
            var result = await _categoryService.GetCategories(active, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetCategories");
            throw;
        }
    }

    [AllowAnonymous]
    [HttpGet]
    [Route("get/{categoryId}")]
    public async Task<IActionResult> GetCategory([FromRoute] int categoryId, CancellationToken ct)
    {
        try
        {
            var result = await _categoryService.GetCategory(categoryId, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetCategory");
            throw;
        }
    }

    [HttpPut]
    [Route("update/{categoryId}")]
    [DevelopmentOnly]
    public async Task<IActionResult> Update([FromRoute] int categoryId, [FromBody] Category category, CancellationToken ct)
    {
        try
        {
            var result = await _categoryService.UpdateCategory(categoryId, category, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateCategory");
            throw;
        }
    }

    [HttpDelete]
    [Route("delete/{categoryId}")]
    [DevelopmentOnly]
    public async Task<IActionResult> Delete([FromRoute] int categoryId, CancellationToken ct)
    {
        try
        {
            var result = await _categoryService.DeleteCategory(categoryId, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteCategory");
            throw;
        }
    }

    [HttpPatch]
    [Route("deactivate/{categoryId}")]
    [DevelopmentOnly]
    public async Task<IActionResult> Deactivate([FromRoute] int categoryId, CancellationToken ct)
    {
        try
        {
            var result = await _categoryService.DeactivateCategory(categoryId, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeactivateCategory");
            throw;
        }
    }

    [HttpPatch]
    [Route("activate/{categoryId}")]
    [DevelopmentOnly]
    public async Task<IActionResult> Activate([FromRoute] int categoryId, CancellationToken ct)
    {
        try
        {
            var result = await _categoryService.ActivateCategory(categoryId, ct);
            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in ActivateCategory");
            throw;
        }
    }
}
