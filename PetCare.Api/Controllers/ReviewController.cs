using PetCare.Services.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.Services.Interfaces;
using PetCare.Services.Models;

namespace PetCare.Api.Controllers;

[Route("[controller]")]
public class ReviewController : BaseController
{
    private readonly ILogger<ReviewController> _logger;
    private readonly IReviewService _reviewService;

    public ReviewController(
        ILogger<ReviewController> logger,
        IReviewService reviewService)
    {
        _logger = logger;
        _reviewService = reviewService;
    }

    [Authorize(Roles = nameof(TipoUsuario.Cliente))]
    [HttpPost]
    [Route("insert")]
    public async Task<IActionResult> Insert(
        [FromBody] Review review, CancellationToken ct)
    {
        try
        {
            review.ClienteId = GetUserId();
            var result = await _reviewService.InsertReview(review, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in InsertReview");
            throw;
        }
    }

    [HttpGet]
    [Route("get")]
    public async Task<IActionResult> GetReviews(CancellationToken ct)
    {
        try
        {
            var result = await _reviewService.GetReviews(ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviews");
            throw;
        }
    }

    [HttpGet]
    [Route("get/{id}")]
    public async Task<IActionResult> GetReviewById(
        [FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var result = await _reviewService.GetReviewById(id, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewById");
            throw;
        }
    }

    [HttpGet]
    [AllowAnonymous]
    [Route("get/provider/{providerId}")]
    public async Task<IActionResult> GetReviewsByProviderId(
        [FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _reviewService
                .GetReviewsByProviderId(providerId, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewsByProviderId");
            throw;
        }
    }

    [HttpGet]
    [Authorize(Roles = nameof(TipoUsuario.Cliente))]
    [Route("get/client")]
    public async Task<IActionResult> GetReviewsByClientId(
        CancellationToken ct)
    {
        try
        {
            var result = await _reviewService
                .GetReviewsByClientId(GetUserId(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewsByClientId");
            throw;
        }
    }

    [HttpGet]
    [Route("get/reservation/{reservationId}")]
    public async Task<IActionResult> GetReviewByReservationId(
        [FromRoute] int reservationId, CancellationToken ct)
    {
        try
        {
            var result = await _reviewService
                .GetReviewByReservationId(reservationId, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetReviewByReservationId");
            throw;
        }
    }

    [Authorize(Roles = nameof(TipoUsuario.Cliente))]
    [HttpPut]
    [Route("update/{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateReviewRequest review,
        CancellationToken ct)
    {
        try
        {
            var result = await _reviewService
                .UpdateReview(id, GetUserId(), review, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in UpdateReview");
            throw;
        }
    }

    [Authorize(Roles = nameof(TipoUsuario.Cliente))]
    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken ct)
    {
        try
        {
            var result = await _reviewService
                .DeleteReview(id, GetUserId(), ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in DeleteReview");
            throw;
        }
    }

    [HttpGet]
    [AllowAnonymous]
    [Route("average/provider/{providerId}")]
    public async Task<IActionResult> GetAverageRatingByProviderId(
        [FromRoute] int providerId, CancellationToken ct)
    {
        try
        {
            var result = await _reviewService
                .GetAverageRatingByProviderId(providerId, ct);

            return StatusCode(result.StatusCode, result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetAverageRatingByProviderId");
            throw;
        }
    }
}